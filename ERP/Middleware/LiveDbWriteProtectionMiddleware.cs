using ERP.Common;

namespace ERP.Middleware
{
    public class LiveDbWriteProtectionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _connectionString;
        private readonly string _liveIdentifier;
        private readonly bool _allowWriteOnLive;

        public LiveDbWriteProtectionMiddleware(RequestDelegate next, IConfiguration config)
        {
            _next = next;
            _connectionString = GlobalVariables.SelectedConnectionString;
            _liveIdentifier = config.GetValue<string>("LiveDatabaseIdentifier") ?? "";
            _allowWriteOnLive = config.GetValue<bool>("AllowWriteOnLive");
        }

        public async Task InvokeAsync(HttpContext context)
        {
            bool isLiveDb = _connectionString.Contains(_liveIdentifier, StringComparison.OrdinalIgnoreCase);

            if (isLiveDb && !_allowWriteOnLive)
            {
                var allowed = new[] { "GET", "OPTIONS" };

                if (!allowed.Contains(context.Request.Method.ToUpper()))
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync("❌ Live DB detected — Write operations are blocked.");
                    return;
                }
            }

            await _next(context);
        }
    }
}
