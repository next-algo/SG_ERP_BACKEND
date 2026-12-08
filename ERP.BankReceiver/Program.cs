using ERP.BankReceiver;
using ERP.Common;
using ERP.Repository.Repository;
using ERP.Service;
using ERP.Service.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Newtonsoft.Json;
using Npgsql;

// Same date handling as the main ERP (Program.cs there) - without it, rows would be written differently.
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

//── Database: the main ERP's database, only BankQRNotifications / GlobalVariables / Masters are touched ──
var configured = builder.Configuration.GetConnectionString("ERP");
if (string.IsNullOrWhiteSpace(configured))
    throw new InvalidOperationException("ConnectionStrings:ERP is not set. Put it in appsettings.Production.json on the server (see README.md).");

//Short timeouts: when the database is down the request must fall back to the spool quickly,
//not hold the bank's call open.
var connection = new NpgsqlConnectionStringBuilder(configured) { Timeout = 5, CommandTimeout = 15 };

builder.Services.AddDbContext<ERP.Repository.DbContext>(options =>
{
    options.UseNpgsql(connection.ConnectionString);
    options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
});

builder.Services.AddScoped<IExternalSystemRepo, ExternalSystemRepo>();
builder.Services.AddScoped<IBankAlfalahQRRepo, BankAlfalahQRRepo>();
builder.Services.AddScoped<IBankAlfalahQRService, BankAlfalahQRService>();

builder.Services.AddSingleton<NotificationSpool>();
builder.Services.AddHostedService<SpoolReplayService>();

//A notification is a few hundred bytes; anything big is not the bank.
const long MAX_BODY_BYTES = 64 * 1024;
builder.Services.Configure<IISServerOptions>(o => o.MaxRequestBodySize = MAX_BODY_BYTES);

builder.Logging.AddFile(Path.Combine(builder.Environment.ContentRootPath, "Logs", "bafl-receiver-{Date}.txt"));

var app = builder.Build();

//IIS hands this app the bank's URL as its root: /api/BankAlfalah/QRNotification arrives here as "".
app.Use((context, next) =>
{
    if (!context.Request.Path.HasValue)
        context.Request.Path = "/";
    return next();
});

//Explicit, so routing sees the path fixed above (otherwise it runs first, before that middleware).
app.UseRouting();

//── The bank's call ─────────────────────────────────────────────────────────
// Always HTTP 200 with the spec's StatusCode/StatusDescription in PascalCase (same as the main ERP).
app.MapPost("/", async (HttpContext http, IBankAlfalahQRService service, NotificationSpool spool, ILogger<Program> logger) =>
{
    var receivedAt = DateTime.UtcNow;
    var remoteIp = http.Connection.RemoteIpAddress?.MapToIPv4().ToString();

    string body;
    try
    {
        using var reader = new StreamReader(http.Request.Body);
        body = await reader.ReadToEndAsync();
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Bank Alfalah notification body could not be read (from {Ip})", remoteIp);
        return Reply(new BAFLNotificationResponseVM { StatusCode = BAFL_QR.CODE_FAILED, StatusDescription = "Invalid request" });
    }

    try
    {
        var response = await service.ProcessNotification(body, remoteIp, receivedAt, BAFL_QR.SOURCE_RECEIVER);
        logger.LogInformation("Notification from {Ip}: {Code} {Description}", remoteIp, response.StatusCode, response.StatusDescription);
        return Reply(response);
    }
    catch (Exception ex)
    {
        //Database unreachable (or any other failure before the row was written): park it on disk.
        try
        {
            await spool.Save(new NotificationSpool.Item { ReceivedAtUtc = receivedAt, RemoteIp = remoteIp, Body = body });
            logger.LogError(ex, "Notification from {Ip} could not be stored - saved to the spool for replay", remoteIp);
        }
        catch (Exception spoolEx)
        {
            //Both the database and the disk failed: the only trace left is this log line.
            logger.LogCritical(spoolEx, "Notification from {Ip} LOST - database and spool both failed. Original error: {Error}", remoteIp, ex.Message);
        }

        return Reply(new BAFLNotificationResponseVM { StatusCode = BAFL_QR.CODE_ERROR, StatusDescription = "Something went wrong" });
    }
});

//── Health: for a monitor or a quick browser check. No secrets, no data. ────
app.MapGet("/health", async (ERP.Repository.DbContext db, NotificationSpool spool) =>
{
    bool database;
    try { database = await db.Database.CanConnectAsync(); }
    catch { database = false; }

    var pending = spool.PendingCount();
    var result = new { status = database ? "ok" : "database unreachable", database, spoolPending = pending, time = DateTime.UtcNow };

    return database ? Results.Ok(result) : Results.Json(result, statusCode: StatusCodes.Status503ServiceUnavailable);
});

app.Run();

static IResult Reply(BAFLNotificationResponseVM response) =>
    Results.Content(JsonConvert.SerializeObject(response), "application/json");
