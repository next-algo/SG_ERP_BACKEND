using ERP.Common;
using ERP.Service;

namespace ERP.Middleware
{
    /// <summary>
    /// User Security Center: every signed-in API request is checked against its session (the "ssid"
    /// claim in the token). A session the server closed — Single Session, admin sign-out, blocked
    /// device, Device Lock turned on — is refused at once instead of when the 8-hour token runs out,
    /// and the token only works from the browser it was issued to (X-Device-Key).
    ///
    /// Tokens issued before this feature carry no "ssid" and pass unchanged until they expire.
    /// The SignalR hub (/users) checks its own token. Answers 401 with { message, code } —
    /// code SESSION_ENDED or DEVICE_MISMATCH — which the frontend turns into a sign-out with the reason.
    /// </summary>
    public class UserSessionGuardMiddleware
    {
        private readonly RequestDelegate _next;

        public UserSessionGuardMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IUserSecurityService userSecurity)
        {
            var sessionId = context.User?.Identity?.IsAuthenticated == true
                ? context.User.FindFirst(UserSecurity.SESSION_CLAIM)?.Value
                : null;

            if (!string.IsNullOrEmpty(sessionId) && !context.Request.Path.StartsWithSegments("/users"))
            {
                var check = await userSecurity.CheckRequest(
                    sessionId,
                    context.Request.Headers[UserSecurity.DEVICE_KEY_HEADER].ToString(),
                    ERP.Common.Helper.UserAgentInfo.ClientIp(context.Connection.RemoteIpAddress));

                if (!check.Allowed)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(new { message = check.Message, code = check.Code }));
                    return;
                }
            }

            await _next(context);
        }
    }
}
