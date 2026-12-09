using ERP;
using ERP.Common;
using ERP.Mapper;
using ERP.Middleware;
using ERP.Repository;
using ERP.WebAPI.Extensions;
using Hangfire;
using Hangfire.PostgreSql;
using HangfireBasicAuthenticationFilter;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using NexupClient;
using Serilog;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.Versioning;
using Asp.Versioning;

var builder = WebApplication.CreateBuilder(args);
var connectionString = " ";
var OldDbConnectionString = string.Empty;
string CurrentMachineName = Environment.MachineName;
var DbConnectionString2 = string.Empty;
var MCDbConnectionString = string.Empty;
var MMKDbConnectionString = string.Empty;
var KNSDbConnectionString = string.Empty;
var LiveData_TestingDB = connectionString = builder.Configuration.GetSection("ENVIROMENT").Value == "LOCAL" ? builder.Configuration.GetSection("ConStrLocal:Debug").Value : builder.Configuration.GetSection("ConStrLive:Debug").Value;
#if DEBUG
if (CurrentMachineName == "AFSHALATHAR")
    connectionString = builder.Configuration.GetSection("ENVIROMENT").Value == "LOCAL" ? builder.Configuration.GetSection("ConStrLocal:Debug").Value : builder.Configuration.GetSection("ConStrLive:Debug").Value;//may be read from your debug connection string from the config file
else
    connectionString = builder.Configuration.GetSection("ENVIROMENT").Value == "LOCAL" ? builder.Configuration.GetSection("ConStrLocal:Debug_o").Value : builder.Configuration.GetSection("ConStrLive:Debug_o").Value;

OldDbConnectionString = builder.Configuration.GetSection("ENVIROMENT").Value == "LOCAL" ? builder.Configuration.GetSection("ConStrLocal:OldDB").Value : builder.Configuration.GetSection("ConStrLive:OldDB").Value;
DbConnectionString2 = builder.Configuration.GetSection("ENVIROMENT").Value == "LOCAL" ? builder.Configuration.GetSection("ConStrLocal:DB2").Value : builder.Configuration.GetSection("ConStrLive:DB2").Value;
MCDbConnectionString = builder.Configuration.GetSection("ENVIROMENT").Value == "LOCAL" ? builder.Configuration.GetSection("ConStrLocal:MCDB").Value : builder.Configuration.GetSection("ConStrLive:MCDB").Value;
MMKDbConnectionString = builder.Configuration.GetSection("ENVIROMENT").Value == "LOCAL" ? builder.Configuration.GetSection("ConStrLocal:MMKDB").Value : builder.Configuration.GetSection("ConStrLive:MMKDB").Value;
KNSDbConnectionString = builder.Configuration.GetSection("ENVIROMENT").Value == "LOCAL" ? builder.Configuration.GetSection("ConStrLocal:KNSDB").Value : builder.Configuration.GetSection("ConStrLive:KNSDB").Value;

#else
connectionString = builder.Configuration.GetConnectionString("Release"); //may be read from your release connection string from the config�file
OldDbConnectionString = builder.Configuration.GetSection("ENVIROMENT").Value == "LOCAL" ? builder.Configuration.GetSection("ConStrLocal:OldDB").Value : builder.Configuration.GetSection("ConStrLive:OldDB").Value;
DbConnectionString2 = builder.Configuration.GetSection("ENVIROMENT").Value == "LOCAL" ? builder.Configuration.GetSection("ConStrLocal:DB2").Value : builder.Configuration.GetSection("ConStrLive:DB2").Value;
MCDbConnectionString = builder.Configuration.GetSection("ENVIROMENT").Value == "LOCAL" ? builder.Configuration.GetSection("ConStrLocal:MCDB").Value : builder.Configuration.GetSection("ConStrLive:MCDB").Value;
MMKDbConnectionString = builder.Configuration.GetSection("ENVIROMENT").Value == "LOCAL" ? builder.Configuration.GetSection("ConStrLocal:MMKDB").Value : builder.Configuration.GetSection("ConStrLive:MMKDB").Value;
KNSDbConnectionString = builder.Configuration.GetSection("ENVIROMENT").Value == "LOCAL" ? builder.Configuration.GetSection("ConStrLocal:KNSDB").Value : builder.Configuration.GetSection("ConStrLive:KNSDB").Value;
#endif

GlobalVariables.SelectedConnectionString = connectionString;

if (builder.Configuration.GetSection("LIVE_DATA_API_DB").Value == "T")
    GlobalVariables.DUMP_LIVE_DATA_TO_LIVE_DB = false;

builder.Host.UseSerilog();
ConfigurationManager Configuration = builder.Configuration;

builder.Services.AddControllers().AddNewtonsoftJson(options =>
    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
);

// Add response compression services
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true; // Enable compression for HTTPS requests
    options.Providers.Add<GzipCompressionProvider>();
    options.Providers.Add<BrotliCompressionProvider>();
});

// Configure compression options
builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest;
});

builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest;
});


#region HangFire Configurations
if (!builder.Configuration.GetSection("HangfireSettings:NOT_RUN_ON").Value.Contains(CurrentMachineName))
{
    // Add services to the container.
    builder.Services.AddHangfire(config =>
                             config.SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                             .UseSimpleAssemblyNameTypeSerializer()
                             .UseDefaultTypeSerializer()
                             .UseStorage(
                                new PostgreSqlStorage(
                                    connectionString,
                                    new PostgreSqlStorageOptions
                                    {
                                        QueuePollInterval = TimeSpan.FromSeconds(10),
                                        JobExpirationCheckInterval = TimeSpan.FromHours(1),
                                        CountersAggregateInterval = TimeSpan.FromMinutes(5),
                                        PrepareSchemaIfNecessary = true,
                                        InvisibilityTimeout = TimeSpan.FromMinutes(160),
                                        SchemaName = "Hangfire"
                                    }
                                )));
    //.AddHangfireServer(options =>
    //{
    //    options.ServerTimeout = TimeSpan.FromMinutes(160); // Set the desired server timeout
    //});
    builder.Services.AddHangfireServer();
}
#endregion

builder.Services.AddControllers();
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

#region Swagger Configurations
var serviceProvider = builder.Services.BuildServiceProvider();
var apiExplorer = serviceProvider.GetRequiredService<IApiDescriptionGroupCollectionProvider>().ApiDescriptionGroups;
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(
    c =>
    {
        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        c.IncludeXmlComments(xmlPath);
        var version = Assembly.GetEntryAssembly().GetCustomAttribute<TargetFrameworkAttribute>().FrameworkName.Split('=')[1];

        foreach (var group in apiExplorer.Items)
        {
            c.SwaggerDoc(group.GroupName, new OpenApiInfo
            {
                Title = $".NET {version}",
                Description = $"{group.GroupName.ToUpper()} API",
                Version = group.GroupName
            });
        }

        c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter JWT Token with bearer format like bearer[space] token",
        });
        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                new string[]{}
            }
        });
    });
#endregion


builder.Services.AddSignalR();

#region Database Configurations
//builder.Services.AddDbContextPool<ERP.Repository.TestingDbContext>(options =>
//{
//    options.UseNpgsql(LiveData_TestingDB);
//    options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
//});

builder.Services.AddDbContextPool<ERP.Repository.DbContext>(options =>
{
    options.UseNpgsql(connectionString);
    options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
});

////For transfer data from one database to another
//builder.Services.AddDbContextPool<DbContext2>(options =>
//{
//    options.UseNpgsql(DbConnectionString2);
//    options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
//});

//For Stock View
builder.Services.AddDbContextPool<MCDbContext>(options =>
{
    options.UseNpgsql(MCDbConnectionString);
});

//For Stock View
builder.Services.AddDbContextPool<MMKDbContext>(options =>
{
    options.UseNpgsql(MMKDbConnectionString);
});

//For Stock View
builder.Services.AddDbContextPool<KNSDbContext>(options =>
{
    options.UseNpgsql(KNSDbConnectionString);
});

////For transfer data from one database to another
//builder.Services.AddDbContextPool<DbContext2>(options =>
//{
//    options.UseMySql(DbConnectionString2, ServerVersion.AutoDetect(DbConnectionString2));
//});

//// For Data Migration of legacy system
//builder.Services.AddDbContextPool<DbContextOld>(options =>
//{
//    options.UseMySql(OldDbConnectionString, ServerVersion.AutoDetect(OldDbConnectionString));
//    options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
//});
#endregion

/*#region Dependency_Injection
//For PDF Library
builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));

// Register the IViewRenderService
builder.Services.AddScoped<IViewRenderService, ViewRenderService>();

builder.Services.AddScoped<ILedgerRepo, LedgerRepo>();

builder.Services.AddScoped<IHeaderRepo, HeaderRepo>();
builder.Services.AddScoped<IHeaderService, HeaderService>();

builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IEmployeeCommissionService, EmployeeCommissionService>();
builder.Services.AddScoped<IIncentiveService, IncentiveService>();

builder.Services.AddScoped<IUserRepo, UserRepo>();
builder.Services.AddScoped<IAccountService, AccountService>();

//builder.Services.AddScoped<IDataMigrationRepo, DataMigrationRepo>();
//builder.Services.AddScoped<IDataMigrationService, DataMigrationService>();

builder.Services.AddScoped<ITypeRepo, TypeRepo>();
builder.Services.AddScoped<ITypeService, TypeService>();

builder.Services.AddScoped<IMasterRepo, MasterRepo>();
builder.Services.AddScoped<IMasterService, MasterService>();

builder.Services.AddScoped<IControlRepo, ControlRepo>();
builder.Services.AddScoped<IControlService, ControlService>();

builder.Services.AddScoped<IBranchRepo, BranchRepo>();
builder.Services.AddScoped<IBranchService, BranchService>();

builder.Services.AddScoped<ICompanyRepo, CompanyRepo>();
builder.Services.AddScoped<ICompanyService, CompanyService>();

builder.Services.AddScoped<ICategoryRepo, CategoryRepo>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

builder.Services.AddScoped<ISeriesRepo, SeriesRepo>();
builder.Services.AddScoped<ISeriesService, SeriesService>();

builder.Services.AddScoped<IBankRepo, BankRepo>();
builder.Services.AddScoped<IBankService, BankService>();

builder.Services.AddScoped<IItemRepo, ItemRepo>();
builder.Services.AddScoped<IItemService, ItemService>();
builder.Services.AddScoped<IItemReportService, ItemReportService>();

builder.Services.AddScoped<ICapacityRepo, CapacityRepo>();
builder.Services.AddScoped<ICapacityService, CapacityService>();

builder.Services.AddScoped<IUniqueCodeService, UniqueCodeService>();
builder.Services.AddSingleton<ILoggerManager, LoggerManager>();
builder.Services.AddSingleton<IBackgroundJobClient, BackgroundJobClient>();
builder.Services.AddSingleton<IRecurringJobManager, RecurringJobManager>();
builder.Services.AddSingleton<IServiceProvider, ServiceProvider>();

builder.Services.AddScoped<IMenuRepo, MenuRepo>();
builder.Services.AddScoped<IMenuService, MenuService>();

builder.Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

builder.Services.AddScoped<IZoneRepo, ZoneRepo>();
builder.Services.AddScoped<IZoneService, ZoneService>();

builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ISMSService, SMSService>();
builder.Services.AddScoped<ISecurityLayerService, SecurityLayerService>();

builder.Services.AddScoped<IAlertRepo, AlertRepo>();
builder.Services.AddScoped<IEmailTemplateRepo, EmailTemplateRepo>();

builder.Services.AddScoped<ISMSTemplateRepo, SMSTemplateRepo>();

builder.Services.AddScoped<ITransactionRepo, TransactionRepo>();


builder.Services.AddScoped<IExternalSystemRepo, ExternalSystemRepo>();
builder.Services.AddScoped<IExternalSystemService, ExternalSystemService>();

builder.Services.AddScoped<IStoreRepo, StoreRepo>();
builder.Services.AddScoped<IStoreService, StoreService>();

builder.Services.AddScoped<IDepartmentRepo, DepartmentRepo>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();

builder.Services.AddScoped<IDesignationRepo, DesignationRepo>();
builder.Services.AddScoped<IDesignationService, DesignationService>();

builder.Services.AddScoped<IPriceChangeRepo, PriceChangeRepo>();
builder.Services.AddScoped<IPriceChangeService, PriceChangeService>();




builder.Services.AddScoped<IAreaRepo, AreaRepo>();
builder.Services.AddScoped<IAreaService, AreaService>();

builder.Services.AddScoped<IRegionalManagerRepo, RegionalManagerRepo>();
builder.Services.AddScoped<IRegionalManagerService, RegionalManagerService>();

builder.Services.AddScoped<ICollectorRepo, CollectorRepo>();
builder.Services.AddScoped<ICollectorService, CollectorService>();

builder.Services.AddScoped<IVerificationRepo, VerificationRepo>();
builder.Services.AddScoped<IVerificationService, VerificationService>();

builder.Services.AddScoped<IGroupRepo, GroupRepo>();
builder.Services.AddScoped<IGroupService, GroupService>();

builder.Services.AddScoped<ICustomerRepo, CustomerRepo>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddScoped<IBlackListRepo, BlackListRepo>();
builder.Services.AddScoped<IBlackListService, BlackListService>();


builder.Services.AddScoped<ICommissionRepo, CommissionRepo>();
builder.Services.AddScoped<ICommissionService, CommissionService>();

builder.Services.AddScoped<IQuotationRepo, QuotationRepo>();
builder.Services.AddScoped<IQuotationService, QuotationService>();

builder.Services.AddScoped<ICustomerMobileRepo, CustomerMobileRepo>();

builder.Services.AddScoped<ILogRepo, LogRepo>();
builder.Services.AddScoped<ILogService, LogService>();

builder.Services.AddScoped<ISoftwareComplaintRepo, SoftwareComplaintRepo>();
builder.Services.AddScoped<ISoftwareComplaintService, SoftwareComplaintService>();


builder.Services.AddScoped<IWhatsappMessageLogsRepo, WhatsappMessageLogsRepo>();
builder.Services.AddScoped<IWhatsappMessageLogsService, WhatsappMessageLogsService>();





builder.Services.AddScoped<IBookedIncentiveHistoryRepo, BookedIncentiveHistoryRepo>();

builder.Services.AddScoped<ISoftwareInvoiceRepo, SoftwareInvoiceRepo>();
builder.Services.AddScoped<ISoftwareInvoiceService, SoftwareInvoiceService>();

builder.Services.AddScoped<IBasicMaintenanceService, BasicMaintenanceService>();
builder.Services.AddScoped<IBasicMaintenanceRepository, BasicMaintenanceRepository>();

builder.Services.AddScoped<IComplaintService, ComplaintService>();
builder.Services.AddScoped<IComplaintRepository, ComplaintRepository>();

builder.Services.AddScoped<IInstallerService, InstallerService>();
builder.Services.AddScoped<IInstallerRepo, InstallerRepo>();

builder.Services.AddScoped<IInstallerPriceListService, InstallerPriceListService>();
builder.Services.AddScoped<IInstallerPriceListRepo, InstallerPriceListRepo>();
#endregion

#region Hangfire Job Interfaces

builder.Services.AddScoped<IEmailJob, EmailJob>();

#endregion
*/

builder.Services.AddProjectServices(builder.Configuration);

// NEXUP Client Kit: support tickets go straight to NEXT ALGO (kit = /NexupClient, STM rules = /NexupClientStm)
builder.Services.AddNexupClient(builder.Configuration);
builder.Services.AddScoped<NexupClient.INexupClientUserInfo, ERP.NexupClientStm.StmNexupUserInfo>();

builder.Services.AddIdentity<User, IdentityRole>(
                opt =>
                {
                    opt.Password.RequiredLength = 8;
                    opt.Password.RequireDigit = true;
                    opt.Password.RequireUppercase = true;
                    opt.Password.RequireNonAlphanumeric = true;
                    opt.Password.RequireLowercase = true;
                    //Sample password: P@ssword1
                })
            .AddEntityFrameworkStores<ERP.Repository.DbContext>()
            .AddDefaultTokenProviders();

#region JWT Authentication
var appSettingsSection = Configuration.GetSection("AppSettings");
builder.Services.Configure<AppSettings>(appSettingsSection);
var appSettings = appSettingsSection.Get<AppSettings>();
var key = System.Text.Encoding.ASCII.GetBytes(appSettings.Secret);
builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddCookie()
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});
#endregion

#region CORS Policies
builder.Services.AddCors(o => o.AddPolicy("MyPolicy", builder =>
{
    builder.WithOrigins(
        "http://localhost:59508",
        "http://localhost:4200",
        "http://localhost:4201",
        "http://localhost:4202",
        "http://localhost:4203",
        "http://localhost:4204",
        "http://localhost:4205",
        "http://localhost:62617",

        "http://localhost:62617",

        "http://10.1.0.8:8000",

        "http://116.58.42.115:8071",

        "http://116.58.42.117",
        "http://116.58.42.117:8086",

        "http://110.39.161.237:8086",






        "http://65.2.136.181:5001",
        "http://157.90.147.20:9002")

    .AllowAnyMethod()
    .AllowAnyHeader()
    .WithExposedHeaders("X-Pagination")
    .WithExposedHeaders("Content-Disposition")
    .AllowCredentials();
}));
#endregion

builder.Services.AddAutoMapper(typeof(AutoMappingProfiles).Assembly);

//builder.Host.UseSerilog((hostContext, services, configuration) =>
//{
//    configuration.MinimumLevel.Information();
//    configuration.WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day);
//});

builder.Services
    .AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1, 0);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions = true;

        options.ApiVersionReader =
            new UrlSegmentApiVersionReader();
    })
    .AddMvc()
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    });



var app = builder.Build();

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

if (!builder.Configuration.GetSection("HangfireSettings:NOT_RUN_ON").Value.Contains(CurrentMachineName))
{
    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        DashboardTitle = "Smart Gear Backend jobs",
        Authorization = new[]
        {
            new HangfireCustomBasicAuthenticationFilter{
                User = builder.Configuration.GetSection("HangfireSettings:UserName").Value,
                Pass = builder.Configuration.GetSection("HangfireSettings:Password").Value
            }
        }
    });

    // Queued Pricing Hub sheets (status "Queue") are applied only by this job. It used to be registered
    // by hand through api/Migration/ProductPriceUpdatingJob and went missing from the Hangfire storage,
    // so queued sheets never applied (STM-1406). Register it on every start so it cannot get lost again.
    try
    {
        app.Services.GetRequiredService<IRecurringJobManager>().AddOrUpdate<ERP.Service.Services.IPriceChangeService>(
            "Product Price Updating Job",
            x => x.UpdatePriceJob(),
            "0 * * * *",
            new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(builder.Configuration.GetSection("AppSettings:STANDARD_TIMEZONE").Value) });
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Could not register the Product Price Updating Job");
    }
}

//// Configure the HTTP request pipeline.

//if (app.Environment.IsDevelopment())
//{
//    app.UseMiddleware<LiveDbWriteProtectionMiddleware>();
//}

if (app.Environment.IsProduction())
{
    app.UseMiddleware<SwaggerAuthMiddleware>();
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    foreach (var group in apiExplorer.Items)
    {
        c.SwaggerEndpoint($"/swagger/{group.GroupName}/swagger.json", $"{group.GroupName.ToUpper()} API");
    }
});

// ADMS attendance devices (/iclock) speak plain HTTP and do not follow redirects — a 307 to
// https would silently stop their punches. Everything else keeps the redirect.
app.UseWhen(ctx => !ctx.Request.Path.StartsWithSegments("/iclock"),
            branch => branch.UseHttpsRedirection());

// Use response compression middleware
app.UseResponseCompression();

// A fresh site has no Resources folder yet; PhysicalFileProvider throws on a missing folder and the app never starts.
var resourcesPath = Path.Combine(Directory.GetCurrentDirectory(), @"Resources");
Directory.CreateDirectory(resourcesPath);
app.UseStaticFiles(new StaticFileOptions()
{
    FileProvider = new PhysicalFileProvider(resourcesPath),
    RequestPath = new PathString("/Resources")
});

//FrontEnd API Consumer Cores Enabling
// Before authentication / authorization (Microsoft's documented order): an expired or invalid
// token is rejected with 401 by authorization, and without CORS headers on that answer the
// browser only shows "status 0 / Unknown Error" — the frontend then can't tell it apart from a
// network failure and never sends the user to the sign-in page.
app.UseCors("MyPolicy");

app.UseAuthentication();

app.UseAuthorization();

// User Security Center: a session the server closed is refused on its next request. After CORS so
// the browser can read the 401 and show the reason.
app.UseMiddleware<UserSessionGuardMiddleware>();

app.MapControllers();

app.MapHub<UsersHub>("/users");

app.Run();