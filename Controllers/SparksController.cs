
using intellectualconversationAPI.Data;
using intellectualconversationAPI.Services;
using intellectualconversationforumAPI.Data;
using intellectualconversationforumAPI.Models.Sparks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using System.Data;
using System.Data.Common;
using System.Security.Claims;

[ApiController]
[Route("[controller]/[action]")]
[Authorize]
public class SparksController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly BlobImageService _blobImageService;
    private readonly UserAuthorizationHelper _userAuthorizationHelper;

    public SparksController(
        AppDbContext context,
        BlobImageService blobImageService,
        UserAuthorizationHelper userAuthorizationHelper)
    {
        _context = context;
        _blobImageService = blobImageService;
        _userAuthorizationHelper = userAuthorizationHelper;
    }

    [HttpGet]
    public async Task<IActionResult> GetSparksTopByActivityCode()
    {
        await _context.Database.OpenConnectionAsync();

        try
        {
            var isAdmin = await _userAuthorizationHelper.IsAdminAsync(
                _context.Database.GetDbConnection(),
                User);

            if (!isAdmin)
                return Forbid();

            // Get the logged-in member from the JWT
            var loggedInUserGuid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(loggedInUserGuid))
                return Unauthorized();

            var connection = _context.Database.GetDbConnection();
            var contributors = new List<GetSparkstopByActivityCode>();

            using var command = connection.CreateCommand();
            command.CommandText = "GetSparksTopByActivityCode";
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new MySqlParameter("viewerGuidIn", MySqlDbType.Guid)
            {
                Value = loggedInUserGuid
            });

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var distanceOrdinal = reader.GetOrdinal("distanceinmiles");
                contributors.Add(new GetSparkstopByActivityCode
                {

                    SparksActivityId = Convert.ToInt32(reader["sparksactivityid"]),
                    ActivityCode = reader["activitycode"].ToString()!,
                    ActivityName = reader["activityname"].ToString()!,
                    UserId = Convert.ToInt32(reader["userid"]),
                    Guid = reader["guid"].ToString()!,
                    Username = reader["username"].ToString()!,
                    Name = reader["name"].ToString()!,
                    Profile = reader["profile"].ToString()!,
                    City = reader["city"].ToString()!,
                    State = reader["state"].ToString()!,
                    DistanceInMiles = reader.IsDBNull(distanceOrdinal)
                            ? null
                            : reader.GetDouble(distanceOrdinal),
                    TotalSparks = Convert.ToInt32(reader["totalsparks"]),
                    ActivityCount = Convert.ToInt32(reader["activitycount"]),
                    RankNumber = Convert.ToInt32(reader["ranknumber"]),
                    ProfileImageKey = reader["profileimagekey"] == DBNull.Value
                        ? null
                        : reader["profileimagekey"].ToString()
                });
            }

            await reader.CloseAsync();

            await _blobImageService.PopulateImageUrlsAsync(
                contributors,
                "profile-images",
                x => x.ProfileImageKey,
                (x, url) => x.ProfileImageUrl = url
            );

            return Ok(contributors);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
        finally
        {
            await _context.Database.CloseConnectionAsync();
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetSparksTopContributors()
    {
        await _context.Database.OpenConnectionAsync();

        try
        {
            var isAdmin = await _userAuthorizationHelper.IsAdminAsync(
                _context.Database.GetDbConnection(),
                User);

            if (!isAdmin)
                return Forbid();

            // Get the logged-in member from the JWT
            var loggedInUserGuid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(loggedInUserGuid))
                return Unauthorized();

            var connection = _context.Database.GetDbConnection();
            var contributors = new List<GetSparksTopContributor>();

            using var command = connection.CreateCommand();
            command.CommandText = "GetSparksTopContributors";
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new MySqlParameter("guidIn",MySqlDbType.Guid)
            {
                Value = loggedInUserGuid
            });
            command.Parameters.Add(new MySqlParameter("limitIn", MySqlDbType.Int32)
            {
                Value = 40
            });

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var distanceOrdinal = reader.GetOrdinal("distanceinmiles");
                contributors.Add(new GetSparksTopContributor
                {
                    UserId = Convert.ToInt32(reader["userid"]),
                    Guid = reader["guid"].ToString()!,
                    Username = reader["username"].ToString()!,
                    Name = reader["name"].ToString()!,
                    Profile = reader["profile"].ToString()!,
                    City = reader["city"].ToString()!,
                    State = reader["state"].ToString()!,
                    DistanceInMiles = reader.IsDBNull(distanceOrdinal)
                            ? null
                            : reader.GetDouble(distanceOrdinal),
                    TotalSparks = Convert.ToInt32(reader["totalsparks"]),
                    ProfileImageKey = reader["profileimagekey"] == DBNull.Value
                        ? null
                        : reader["profileimagekey"].ToString()
                });
            }

            await reader.CloseAsync();

            await _blobImageService.PopulateImageUrlsAsync(
                contributors,
                "profile-images",
                x => x.ProfileImageKey,
                (x, url) => x.ProfileImageUrl = url
            );

            return Ok(contributors);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
        finally
        {
            await _context.Database.CloseConnectionAsync();
        }
    }
}

