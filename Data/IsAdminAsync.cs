
using System.Data;
using System.Data.Common;
using System.Security.Claims;

namespace intellectualconversationforumAPI.Data
{
    public class UserAuthorizationHelper
    {
        public async Task<bool> IsAdminAsync(
            DbConnection connection,
            ClaimsPrincipal user)
        {
            var userIdClaim = user.FindFirst("userid")?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                return false;

            using var command = connection.CreateCommand();

            command.CommandText = "GetUserTypeById";
            command.CommandType = CommandType.StoredProcedure;

            var parameter = command.CreateParameter();
            parameter.ParameterName = "useridIn";
            parameter.Value = userId;
            command.Parameters.Add(parameter);

            var result = await command.ExecuteScalarAsync();

            return result != null &&
                   result != DBNull.Value &&
                   Convert.ToInt32(result) == 1;
        }
    }
}
