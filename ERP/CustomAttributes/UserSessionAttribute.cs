using ERP.Common;
using Microsoft.AspNetCore.Mvc.Filters;
using System.IdentityModel.Tokens.Jwt;

namespace ERP.CustomAttributes
{
    public class UserSessionAttribute : Attribute, IAuthorizationFilter
    {
        /// <summary>
        /// On Executing of Method
        /// </summary>
        /// <param name="context"></param>
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            string token = context.HttpContext.Request.Headers["Authorization"].ToString()
                                  .Replace("Bearer ", "");

            if (string.IsNullOrEmpty(token))
            {
                return;
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtToken = tokenHandler.ReadJwtToken(token);

            UserSession.Temp_UserName = context.HttpContext.Request.Headers["UserName"].ToString().ToUpper();
            UserSession.UserID = jwtToken.Claims.First(claim => claim.Type == "nameid").Value;
            UserSession.UserName = jwtToken.Claims.First(claim => claim.Type == "unique_name").Value;
            UserSession.UserRole = jwtToken.Claims.First(claim => claim.Type == "role").Value;
            UserSession.IsChangeLogAllow = UserSession.UserRole == Roles.SuperAdmin || UserSession.UserRole == Roles.Admin ? true : false;

            //if (jwtToken.Claims.First(claim => claim.Type == "nameid").Value != Common.UserSession.UserID)
            //{
            //    UserSession.UserID = jwtToken.Claims.First(claim => claim.Type == "nameid").Value;
            //    UserSession.UserName = jwtToken.Claims.First(claim => claim.Type == "unique_name").Value;
            //    UserSession.UserRole = jwtToken.Claims.First(claim => claim.Type == "role").Value;
            //    UserSession.IsChangeLogAllow = UserSession.UserRole == Roles.SuperAdmin || UserSession.UserRole == Roles.Admin ? true : false;
            //}
        }
    }
}
