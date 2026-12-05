using intellectualconversationAPI.Data;
using intellectualconversationAPI.Models;
using intellectualconversationforumAPI.Models.Reported;
using intellectualconversationforumAPI.Models.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using System.Data;

namespace intellectualconversationforumAPI.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")] // Adds the method name to the URL path
    public class SiteSettingsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AnnouncementController> _logger;

        public SiteSettingsController(
            AppDbContext context,
            ILogger<AnnouncementController> logger)
        {
            _context = context;
            _logger = logger;
        }


        [HttpPut]
        public async Task<IActionResult> UpdateSiteSetting(
            [FromBody] FormSiteSettingUpdate model)
        {
            var connection = (MySqlConnection)_context.Database.GetDbConnection();

            bool openedConnection = false;

            try
            {
                if (connection.State != ConnectionState.Open)
                {
                    await connection.OpenAsync();
                    openedConnection = true;
                }

                await using var command = new MySqlCommand("UpdateSiteSetting", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@settingkeyIn", MySqlDbType.VarChar).Value = model.SettingKey;
                command.Parameters.Add("@settingvalueIn", MySqlDbType.VarChar).Value =
                    model.SettingValue ?? (object)DBNull.Value;

                await using var reader = await command.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Setting not found."
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Site Setting updated successfully."
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
            finally
            {
                if (openedConnection)
                {
                    await connection.CloseAsync();
                }
            }
        }

        [HttpGet(Name = "GetSiteSettings")]
        public async Task<ActionResult<List<SiteSetting>>> GetSiteSettings()
        {
            var getRecords = await _context.SiteSetting
                .FromSqlRaw("CALL GetSiteSettings()")
                .ToListAsync();

            return Ok(getRecords);
        }
    }
}
