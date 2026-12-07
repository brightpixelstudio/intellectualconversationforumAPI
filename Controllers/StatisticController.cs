using Microsoft.AspNetCore.Mvc;
using intellectualconversationAPI.Data;
using Microsoft.EntityFrameworkCore;
using intellectualconversationAPI.Models.Statsitics;
using intellectualconversationAPI.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using MySqlConnector;

namespace intellectualconversationforumAPI.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")] // Adds the method name to the URL path
    public class StatisticController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<UserController> _logger;
        private readonly string _profileImagesContainer;
        private readonly BlobImageService _blobImageService;

        public StatisticController(ILogger<UserController> logger, AppDbContext context, IConfiguration configuration, BlobImageService blobImageService)
        {
            _logger = logger;
            _context = context;

            _blobImageService = blobImageService;

            _profileImagesContainer =
                configuration["AzureStorage:ProfileImagesContainerName"]
                ?? throw new InvalidOperationException(
                    "Profile images container is missing.");
        }

        [HttpGet(Name = "GetMostPopularCatagories")]
        public async Task<ActionResult<IEnumerable<GetMostPopularCatagories>>> GetMostPopularCatagories()
        {
            // MySQL utilizes the 'CALL' syntax
            var getrecords = await _context.GetMostPopularCatagories
                .FromSqlRaw("CALL GetMostPopularCatagories()")
                .ToListAsync();

            if (getrecords.Count == 0)
                return NotFound();

            // return results
            return Ok(getrecords);
        }
        
        [Authorize]
        [HttpGet(Name = "GetMostPostsMembers")]
        public async Task<ActionResult<IEnumerable<GetMostPostsMembers>>> GetMostPostsMembers()
        {
            // Get the logged-in member from the JWT
            var loggedInUserGuid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(loggedInUserGuid))
                return Unauthorized();

            // Define parameter
            var viewGuidIn = new MySqlParameter("@viewGuidIn", loggedInUserGuid);

            // MySQL utilizes the CALL syntax
            var getrecords = await _context.GetMostPostsMembers
                .FromSqlRaw("CALL GetMostPostsMembers({0})", viewGuidIn)
                .ToListAsync();

            if (getrecords.Count == 0)
                return NotFound();

            await _blobImageService.PopulateImageUrlsAsync(
                getrecords,
                "profile-images",
                record => record.profileimagekey,
                (record, url) => record.profileimageurl = url);

            return Ok(getrecords);
        }

        [HttpGet(Name = "GetMostPopularPostWithComments")]
        public async Task<ActionResult<IEnumerable<GetMostPopularPostWithComments>>> GetMostPopularPostWithComments()
        {
            // MySQL utilizes the 'CALL' syntax
            var getrecords = await _context.GetMostPopularPostWithComments
                .FromSqlRaw("CALL GetMostPopularPostWithComments()")
                .ToListAsync();

            if (getrecords.Count == 0)
                return NotFound();

            await _blobImageService.PopulateImageUrlsAsync(
                getrecords,
                "profile-images",
                record => record.profileimagekey,
                (record, url) => record.profileimageurl = url);

            // return results
            return Ok(getrecords);
        }

        [HttpGet(Name = "GetHighestRatingPosts")]
        public async Task<ActionResult<IEnumerable<GetHighestRatingPosts>>> GetHighestRatingPosts()
        {
            // MySQL utilizes the 'CALL' syntax
            var getrecords = await _context.GetHighestRatingPosts
                .FromSqlRaw("CALL GetHighestRatingPosts()")
                .ToListAsync();

            if (getrecords.Count == 0)
                return NotFound();

            await _blobImageService.PopulateImageUrlsAsync(
                getrecords,
                "profile-images",
                record => record.profileimagekey,
                (record, url) => record.profileimageurl = url);

            // return results
            return Ok(getrecords);
        }

        [HttpGet(Name = "GetStatisticsMember")]
        public async Task<ActionResult<GetStatisticsMember>> GetStatisticsMember(
            Guid userguid)
        {
            var records = await _context.GetStatisticsMember
                .FromSqlRaw(
                    "CALL GetStatisticsMember({0})",
                    userguid.ToString())
                .ToListAsync();

            var getrecord = records.FirstOrDefault();

            if (getrecord == null)
                return NotFound();

            return Ok(getrecord);
        }
    }
}
