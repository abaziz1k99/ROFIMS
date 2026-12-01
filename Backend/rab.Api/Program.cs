using Data;
using Handler.MovementInfo;
using Handler.PresentStatusInfo;
using Handler.Scheduling;
using Hangfire;
using Hangfire.SqlServer;
using Identity.Interfaces;
using Identity.Models;
using Identity.Services;
using Interfaces;
using Logger;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using rab.Api.Hangfire;
using rab.Models;
using Repositories;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.HttpOverrides;
using Serilog;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(builder.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .CreateLogger();
builder.Host.UseSerilog(Log.Logger);

// Add services to the container.
// Azure Communication Services email transport - replaced by the RAB on-prem SMTP relay below.
//GlobalVar.EmailConnectionString = builder.Configuration["User:EmailConnectionString"];

// RAB on-prem SMTP relay. Port 465 is implicit TLS, which is why the sender uses MailKit:
// System.Net.Mail.SmtpClient only speaks STARTTLS and would hang on connect against 465.
GlobalVar.SmtpServer = builder.Configuration["SmtpSettings:Server"];
GlobalVar.SmtpPort = builder.Configuration.GetValue("SmtpSettings:Port", 465);
GlobalVar.SmtpSecureSocketOptions = builder.Configuration["SmtpSettings:SecureSocketOptions"] ?? "SslOnConnect";
GlobalVar.SmtpSenderName = builder.Configuration["SmtpSettings:SenderName"];
GlobalVar.SmtpSenderEmail = builder.Configuration["SmtpSettings:SenderEmail"];
GlobalVar.SmtpUsername = builder.Configuration["SmtpSettings:Username"];
GlobalVar.SmtpPassword = builder.Configuration["SmtpSettings:Password"];
GlobalVar.SmtpAllowInvalidCertificate = builder.Configuration.GetValue("SmtpSettings:AllowInvalidCertificate", false);
GlobalVar.SmtpTimeoutSeconds = builder.Configuration.GetValue("SmtpSettings:TimeoutSeconds", 30);
GlobalVar.SmtpDeliverableDomains = builder.Configuration.GetSection("SmtpSettings:DeliverableDomains").Get<string[]>()
    ?? Array.Empty<string>();

GlobalVar.TokenLive = builder.Configuration["User:TokenLive"];
GlobalVar.RefreshTokenLive = builder.Configuration["User:RefreshTokenLive"];
GlobalVar.DbConnection = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddScoped<Identity.Interfaces.IIdentityService, Services.IdentityService>();
builder.Services.AddScoped<Identity.Interfaces.IUserAccessRuleService, Services.UserAccessRuleService>();
builder.Services.AddScoped<UserSessionAccess>();
builder.Services.AddScoped<UserSessionJwtEvents>();
builder.Services.AddSingleton<UserIpConnections>();
builder.Services.AddScoped<OrganizationDataScope>();
builder.Services.AddScoped<rab.Api.Services.EmployeeLookupScope>();
builder.Services.AddScoped<rab.Api.Services.OrganizationScopeService>();
builder.Services.AddScoped<rab.Api.Services.OrganizationNotificationAccess>();
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.ForwardLimit = builder.Configuration.GetValue("ForwardedHeaders:ForwardLimit", 1);
    if (options.ForwardLimit < 1) throw new InvalidOperationException("ForwardedHeaders:ForwardLimit must be positive.");
    // Retain the framework's loopback trust defaults. Add only actual deployment proxies.
    foreach (var proxy in builder.Configuration.GetSection("ForwardedHeaders:KnownProxies").Get<string[]>() ?? [])
        options.KnownProxies.Add(System.Net.IPAddress.Parse(proxy));
});

// NOTE: AddDbContext (NOT AddDbContextPool) for the audited Entity context.
// Audit.NET's AuditSaveChangesInterceptor is STATEFUL (it holds the current audit scope in
// instance fields between SavingChanges and SavedChanges). With a pool, EF builds the options
// once and would share a SINGLE interceptor instance across every pooled context, so concurrent
// requests corrupt each other's audit scope -> "second operation"/"disposed context" errors.
// A non-pooled registration builds options per scope, giving each context its OWN interceptor.
// The (sp, options) overload forces the options (and therefore a fresh interceptor) to be built
// per scope, so the stateful interceptor is never shared across contexts.
builder.Services.AddDbContext<Entity>((sp, options) =>
   options.UseSqlServer(GlobalVar.DbConnection,
       sql =>
       {
           sql.CommandTimeout(120);
           // Self-heal transient SQL failures (e.g. SQL Server still recovering
           // after a server reboot, brief network blips). Without this, the very
           // first query after a cold boot could fault the request/host.
           sql.EnableRetryOnFailure(maxRetryCount: 5,
               maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null);
       })
   // CRUD audit logging: writes one AuditLog row per change (durable, awaited, not fire-and-forget).
   .AddInterceptors(new Audit.EntityFramework.AuditSaveChangesInterceptor()));

builder.Services.AddDbContextPool<IdentityDB>(options =>
    options.UseSqlServer(GlobalVar.DbConnection,
        sql => sql.EnableRetryOnFailure(maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null)));

builder.Services.AddDbContextPool<ApplicationDbContext>(options =>
    options.UseSqlServer(GlobalVar.DbConnection,
        sql => sql.EnableRetryOnFailure(maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null)));

builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
    .AddRoles<ApplicationRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.SignIn.RequireConfirmedEmail = true;
});

builder.Services.AddSingleton<ICustomLogger, CustomLogger>();
builder.Services.AddHealthChecks().AddDbContextCheck<Entity>();

builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<rab.Api.Services.ProfileSpecialViewService>();
builder.Services.AddControllers(options => options.Filters.Add<rab.Api.Filters.ProfileSensitiveDataFilter>());
builder.Services.AddTransient<IEmailSender<ApplicationUser>, Services.IdentityEmailSender>();
builder.Services.AddScoped<IUserRightsService, UserRightsService>();

// CRUD audit logging - current user resolution + read-only query API.
builder.Services.AddScoped<rab.Api.Services.ICurrentUser, rab.Api.Services.CurrentUser>();
builder.Services.AddScoped<rab.Api.Services.IAuditQueryService, rab.Api.Services.AuditQueryService>();

builder.Services.AddScoped<IAddressInfo, AddressInfoReposit>();
builder.Services.AddScoped<IAddressInfoByEmployeeViewQuery, AddressInfoByEmployeeViewQuery>();
builder.Services.AddScoped<IAdditionalRemarksInfo, AdditionalRemarksInfoReposit>();
builder.Services.AddScoped<ICalendarEventInfo, CalendarEventInfoReposit>();
builder.Services.AddScoped<IBankAccInfo, BankAccInfoReposit>();
builder.Services.AddScoped<IBankAccInfoByEmployeeViewQuery, BankAccInfoByEmployeeViewQuery>();
builder.Services.AddScoped<ICommonCode, CommonCodeReposit>();
builder.Services.AddScoped<ICourseInfo, CourseInfoReposit>();
builder.Services.AddScoped<ICourseInfoByEmployeeViewQuery, CourseInfoByEmployeeViewQuery>();
builder.Services.AddScoped<IEmployeesNotCompletedByCourseQuery, EmployeesNotCompletedByCourseQuery>();
builder.Services.AddScoped<IDisciplineInfo, DisciplineInfoReposit>();
builder.Services.AddScoped<IDisciplineInfoByEmployeeViewQuery, DisciplineInfoByEmployeeViewQuery>();
builder.Services.AddScoped<IEducationInfo, EducationInfoReposit>();
builder.Services.AddScoped<IEducationInfoByEmployeeViewQuery, EducationInfoByEmployeeViewQuery>();
builder.Services.AddScoped<IEmployeeInfo, EmployeeInfoReposit>();
builder.Services.AddScoped<IFaceSearchHistory, FaceSearchHistoryReposit>();
builder.Services.AddScoped<IEmployeeListQuery, EmployeeListQuery>();
builder.Services.AddScoped<ISupernumeraryListQuery, SupernumeraryListQuery>();
builder.Services.AddScoped<IDraftPostingService, DraftPostingService>();
builder.Services.AddScoped<IPostingOrderService, PostingOrderService>();
builder.Services.AddScoped<IOfficeOrderService, OfficeOrderService>();
builder.Services.AddScoped<IExBdLeaveOfficeOrderService, ExBdLeaveOfficeOrderService>();
builder.Services.AddScoped<IExBdLeaveClearanceService, ExBdLeaveClearanceService>();
builder.Services.AddScoped<IPostingReceive, PostingReceiveReposit>();
builder.Services.AddScoped<IDraftCourseService, DraftCourseService>();
builder.Services.AddScoped<ISupernumeraryEmpProfileQuery, SupernumeraryEmpProfileQuery>();
builder.Services.AddScoped<IEmployeeServiceOverviewQuery, EmployeeServiceOverviewQuery>();
builder.Services.AddScoped<IDynamicSearchQuery, DynamicSearchQuery>();
builder.Services.AddScoped<IDynamicReportQuery, DynamicReportQuery>();
builder.Services.AddScoped<IExMemberServiceOverviewQuery, ExMemberServiceOverviewQuery>();
builder.Services.AddScoped<IServingMemberFilterOptionsQuery, ServingMemberFilterOptionsQuery>();
builder.Services.AddScoped<IEmployeePersonalServiceOverviewQuery, EmployeePersonalServiceOverviewQuery>();
builder.Services.AddScoped<IEmployeeSearchInfoQuery, EmployeeSearchInfoQuery>();
builder.Services.AddScoped<IReportQuery, ReportQuery>();
builder.Services.AddScoped<IManpowerSummaryQuery, ManpowerSummaryQuery>();
builder.Services.AddScoped<IRankWiseManpowerQuery, RankWiseManpowerQuery>();
builder.Services.AddScoped<IEquivalentNameWiseManpowerQuery, EquivalentNameWiseManpowerQuery>();
builder.Services.AddScoped<IMotherUnitWiseManpowerQuery, MotherUnitWiseManpowerQuery>();
builder.Services.AddScoped<ICorpsWiseManpowerQuery, CorpsWiseManpowerQuery>();
builder.Services.AddScoped<ITradeWiseManpowerQuery, TradeWiseManpowerQuery>();
builder.Services.AddScoped<IMemberTypeWiseManpowerQuery, MemberTypeWiseManpowerQuery>();
builder.Services.AddScoped<IUnitWiseBarChartQuery, UnitWiseBarChartQuery>();
builder.Services.AddScoped<IUnitRankWiseManpowerQuery, UnitRankWiseManpowerQuery>();
builder.Services.AddScoped<IUnitTradeWiseManpowerQuery, UnitTradeWiseManpowerQuery>();
builder.Services.AddScoped<IUnitSpecialQualificationWiseManpowerQuery, UnitSpecialQualificationWiseManpowerQuery>();
builder.Services.AddScoped<IAllocateRabIdService, AllocateRabIdService>();

builder.Services.AddScoped<IFamilyInfo, FamilyInfoReposit>();
builder.Services.AddScoped<IFamilyInfoByEmployeeViewQuery, FamilyInfoByEmployeeViewQuery>();
builder.Services.AddScoped<IExBdLeaveApplication, ExBdLeaveApplicationReposit>();
builder.Services.AddScoped<IExBdLeaveApplicationListViewQuery, ExBdLeaveApplicationListViewQuery>();
builder.Services.AddScoped<IExBdLeaveApplicationProgressQuery, ExBdLeaveApplicationProgressQuery>();
builder.Services.AddScoped<INoteSheetExBdLeavePreviewQuery, NoteSheetExBdLeavePreviewQuery>();
builder.Services.AddScoped<IExBdLeaveNoteSheetBodyDataQuery, ExBdLeaveNoteSheetBodyDataQuery>();
builder.Services.AddScoped<IForeignVisitFamilyInfo, ForeignVisitFamilyInfoReposit>();
builder.Services.AddScoped<IForeignVisitInfo, ForeignVisitInfoReposit>();
builder.Services.AddScoped<IForeignVisitInfoByEmployeeViewQuery, ForeignVisitInfoByEmployeeViewQuery>();
builder.Services.AddScoped<ILeaveInfo, LeaveInfoReposit>();
builder.Services.AddScoped<ILeaveInfoByEmployeeViewQuery, LeaveInfoByEmployeeViewQuery>();
builder.Services.AddScoped<ILeaveApplication, LeaveApplicationReposit>();
builder.Services.AddScoped<ILeaveApplicationFilteredPaginatedQuery, LeaveApplicationFilteredPaginatedQuery>();
builder.Services.AddScoped<IMedicalInfo, MedicalInfoReposit>();
builder.Services.AddScoped<IMOServHistory, MOServHistoryReposit>();
builder.Services.AddScoped<IMOServHistoryByEmployeeViewQuery, MOServHistoryByEmployeeViewQuery>();
builder.Services.AddScoped<IMotherOrg, MotherOrgReposit>();
builder.Services.AddScoped<IMotherOrgOfficeHead, MotherOrgOfficeHeadReposit>();

builder.Services.AddScoped<IMovementInfo, MovementInfoReposit>();
builder.Services.AddScoped<INomineeInfo, NomineeInfoReposit>();
builder.Services.AddScoped<IPreviousRABServiceInfo, PreviousRABServiceInfoReposit>();
builder.Services.AddScoped<IDirectPostingHistory, DirectPostingHistoryReposit>();
builder.Services.AddScoped<IPreviousRABServiceViewQuery, PreviousRABServiceViewQuery>();
builder.Services.AddScoped<INoteSheetApproveInfo, NoteSheetApproveInfoReposit>();
builder.Services.AddScoped<INoteSheetInfo, NoteSheetInfoReposit>();
builder.Services.AddScoped<INoteSheetBackHistory, NoteSheetBackHistoryReposit>();
builder.Services.AddScoped<INoteSheetReferenceEmployee, NoteSheetReferenceEmployeeReposit>();
builder.Services.AddScoped<INoteSheetTemplate, NoteSheetTemplateReposit>();
builder.Services.AddScoped<IPermPostingMotherOrg, PermPostingMotherOrgReposit>();
builder.Services.AddScoped<IPermanentPostingMORecord, PermanentPostingMORecordReposit>();
builder.Services.AddScoped<IPermanentPostingJoineeDetail, PermanentPostingJoineeDetailReposit>();
builder.Services.AddScoped<IPersonalInfo, PersonalInfoReposit>();

builder.Services.AddScoped<IPresentStatusInfo, PresentStatusInfoReposit>();
builder.Services.AddScoped<IPromotionInfo, PromotionInfoReposit>();
builder.Services.AddScoped<IPromotionInfoByEmployeeViewQuery, PromotionInfoByEmployeeViewQuery>();
builder.Services.AddScoped<IRankConfirmationInfo, RankConfirmationInfoReposit>();

builder.Services.AddScoped<IBank, BankReposit>();
builder.Services.AddScoped<IBankBranch, BankBranchReposit>();
builder.Services.AddScoped<IRABUnitAOR, RABUnitAORReposit>();
builder.Services.AddScoped<IEducationQualificationDepartment, EducationQualificationDepartmentReposit>();
builder.Services.AddScoped<IRABUnitCamp, RABUnitCampReposit>();
builder.Services.AddScoped<IRABUnitLocation, RABUnitLocationReposit>();
builder.Services.AddScoped<ITrainingInstitute, TrainingInstituteReposit>();
builder.Services.AddScoped<IRankEquivalent, RankEquivalentReposit>();
builder.Services.AddScoped<IMotherOrgRankVacancy, MotherOrgRankVacancyReposit>();
builder.Services.AddScoped<IMotherOrgRankVacancyDistribution, MotherOrgRankVacancyDistributionReposit>();
builder.Services.AddScoped<IMotherOrgVacancyLock, MotherOrgVacancyLockReposit>();
builder.Services.AddScoped<IEquivalentNameVacancyDistribution, EquivalentNameVacancyDistributionReposit>();
builder.Services.AddScoped<IEquivalentNameVacancyLock, EquivalentNameVacancyLockReposit>();
builder.Services.AddScoped<IRabIdSerial, RabIdSerialReposit>();
builder.Services.AddScoped<INoteSheetNumberConfig, NoteSheetNumberConfigReposit>();
builder.Services.AddScoped<INoteSheetStyleConfig, NoteSheetStyleConfigReposit>();
builder.Services.AddScoped<ILeaveCardNumberConfig, LeaveCardNumberConfigReposit>();
builder.Services.AddScoped<IPostingOrderNumberConfig, PostingOrderNumberConfigReposit>();
builder.Services.AddScoped<IOnulipiConfig, OnulipiConfigReposit>();
builder.Services.AddScoped<IMovementLetterNumberConfig, MovementLetterNumberConfigReposit>();
builder.Services.AddScoped<INoteSheetApproverConfig, NoteSheetApproverConfigReposit>();

builder.Services.AddScoped<IDirectMessage, DirectMessageReposit>();
builder.Services.AddScoped<IChatGroup, ChatGroupReposit>();
builder.Services.AddScoped<IChatGroupMember, ChatGroupMemberReposit>();
builder.Services.AddScoped<IGroupMessage, GroupMessageReposit>();

builder.Services.AddScoped<IIdentityUserMapping, IdentityUserMappingReposit>();
builder.Services.AddScoped<IIdentityUserMappingQuery, IdentityUserMappingQuery>();
builder.Services.AddScoped<IIdentityUserMemberTypeAccess, IdentityUserMemberTypeAccessReposit>();
builder.Services.AddScoped<IIdentityUserMemberTypeAccessQuery, IdentityUserMemberTypeAccessQuery>();
builder.Services.AddScoped<IIdentityUserRabUnitAccess, IdentityUserRabUnitAccessReposit>();
builder.Services.AddScoped<IIdentityUserRabUnitAccessQuery, IdentityUserRabUnitAccessQuery>();
builder.Services.AddScoped<ILeaveApprovalNotifier, rab.Api.Services.LeaveApprovalNotifier>();
builder.Services.AddScoped<INotificationPersistService, rab.Api.Services.NotificationPersistService>();
builder.Services.AddScoped<INoticePublishNotifier, rab.Api.Services.NoticePublishNotifier>();
builder.Services.AddScoped<INoteSheetApprovalNotifier, rab.Api.Services.NoteSheetApprovalNotifier>();
builder.Services.AddScoped<IMovementGeneratedNotifier, rab.Api.Services.MovementGeneratedNotifier>();

builder.Services.AddScoped<IMenu, MenuReposit>();
builder.Services.AddScoped<IRoleMenuPermission, RoleMenuPermissionReposit>();

builder.Services.AddScoped<INotice, NoticeReposit>();
builder.Services.AddScoped<INoticeRecipient, NoticeRecipientReposit>();

// System Monitoring
builder.Services.AddSingleton<rab.Api.Services.SystemMetricsService>();
builder.Services.AddHostedService<rab.Api.Services.MetricsBroadcaster>();

// Hangfire job classes (deferred status side-effects).
// Hangfire activates these via the DI container, so they need the same scope
// as the DbContext they depend on.
builder.Services.AddScoped<IMovementStatusJob, MovementStatusJob>();
builder.Services.AddScoped<IPresentStatusActivationJob, PresentStatusActivationJob>();
builder.Services.AddScoped<Handler.FaceSearch.IFaceSearchHistoryCleanupJob, Handler.FaceSearch.FaceSearchHistoryCleanupJob>();
builder.Services.AddScoped<Handler.Notice.INoticeExpiryJob, Handler.Notice.NoticeExpiryJob>();
builder.Services.AddScoped<Handler.Notice.INoticeExpirySweepJob, Handler.Notice.NoticeExpirySweepJob>();

// Scheduler service used by command handlers to defer status changes, plus
// the daily defensive sweeper that re-runs missed/stuck rows.
builder.Services.AddScoped<IScheduledStatusJobService, ScheduledStatusJobService>();
builder.Services.AddScoped<IScheduledStatusJobSweeper, ScheduledStatusJobSweeper>();

// ── Hangfire — background scheduler + dashboard ───────────────────────
// Storage lives in the same SQL database under a separate [hangfire] schema
// so it cannot collide with application tables. PrepareSchemaIfNecessary
// auto-creates Hangfire's internal tables on first run; no manual migration.
builder.Services.AddHangfire(config => config
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(GlobalVar.DbConnection, new SqlServerStorageOptions
    {
        SchemaName = "hangfire",
        PrepareSchemaIfNecessary = true,
        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
        QueuePollInterval = TimeSpan.Zero,
        UseRecommendedIsolationLevel = true,
        DisableGlobalLocks = true
    }));

builder.Services.AddHangfireServer(options =>
{
    options.WorkerCount = Math.Max(Environment.ProcessorCount, 2);
    options.ServerName  = $"rofims-{Environment.MachineName}";
});

// Face Recognition API proxy (separate Python/FastAPI service).
builder.Services.AddHttpClient<rab.Api.Services.IFaceRecognitionClient, rab.Api.Services.FaceRecognitionClient>(client =>
{
    var baseUrl = builder.Configuration["FaceApi:BaseUrl"] ?? "http://localhost:8000";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(120); // first request may load ML models
});

// Register MediatR
var coreModuleTypes = new[]
{
    typeof(rab.CommonCommand),
    typeof(rab.CommonHandler),
    typeof(rab.CommonInterface),
    typeof(rab.CommonQuery),
    typeof(rab.CommonRepository),
    typeof(rab.CommonModel)
};
var assem = coreModuleTypes.Select(x => x.Assembly).ToArray();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(assem));

//builder.Services.AddMediatR(cfg =>
//{
//    cfg.RegisterServicesFromAssemblies(typeof(Program).Assembly);
//});

var corsOrigins = builder.Configuration.GetSection("CorsOrigins").Get<string[]>()
    ?? builder.Configuration["CorsOrigins"]?.Split(';', StringSplitOptions.RemoveEmptyEntries)
    ?? new[] { "http://localhost:4200", "https://localhost:4200" };

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(corsBuilder =>
    {
        corsBuilder
            .WithOrigins(corsOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Enable OpenAPI generation (document endpoint)
builder.Services.AddOpenApi();

var bindJwtSettings = new JwtSettings();
builder.Configuration.Bind("JsonWebTokenKeys", bindJwtSettings);
builder.Services.AddSingleton(bindJwtSettings);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
    {
        ValidateIssuerSigningKey = bindJwtSettings.ValidateIssuerSigningKey,
        IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(bindJwtSettings.IssuerSigningKey)),
        ValidateIssuer = bindJwtSettings.ValidateIssuer,
        ValidIssuer = bindJwtSettings.ValidIssuer,
        ValidateAudience = bindJwtSettings.ValidateAudience,
        ValidAudience = bindJwtSettings.ValidAudience,
        RequireExpirationTime = bindJwtSettings.RequireExpirationTime,
        ValidateLifetime = bindJwtSettings.ValidateLifetime,
        ClockSkew = TimeSpan.FromMinutes(2),
    };
    options.EventsType = typeof(UserSessionJwtEvents);
});

builder.Services.AddSignalR(options => options.AddFilter<rab.Api.Hubs.UserIpBindingHubFilter>());

var app = builder.Build();

// Configure CRUD audit logging once at startup. Captures the singleton
// IHttpContextAccessor so the audit pipeline can read the current JWT user.
rab.Api.Extensions.AuditSetup.ConfigureAuditing(
    app.Services.GetRequiredService<IHttpContextAccessor>());

app.MapDefaultEndpoints();
app.UseStaticFiles();
// Expose OpenAPI JSON at: /openapi/v1.json
app.MapOpenApi("/openapi/v1.json");
app.MapScalarApiReference();

// ── Startup DB readiness gate + seeding ──────────────────────────────
// ROOT CAUSE of "ASP.NET failed after a server reboot": IIS/the app pool
// often starts BEFORE the local SQL Server service has finished recovering
// its databases. The seed below issues SQL queries during startup; if SQL
// isn't ready yet it used to throw and abort the whole process (HTTP 500.30,
// ANCM in-process start failure), requiring a manual app/IIS restart.
// We now wait for SQL to become reachable (bounded retries) before seeding,
// so a cold-boot race self-heals instead of crashing the host.
{
    const int maxAttempts = 30;                         // ~ up to ~5 min total
    var delay = TimeSpan.FromSeconds(10);
    for (var attempt = 1; ; attempt++)
    {
        try
        {
            using var startupScope = app.Services.CreateScope();
            var sp = startupScope.ServiceProvider;
            var db = sp.GetRequiredService<ApplicationDbContext>();
            // Cheap reachability probe; throws if SQL isn't accepting connections yet.
            if (!db.Database.CanConnect())
                throw new InvalidOperationException("SQL Server is not yet accepting connections.");

            //db.Database.Migrate();
            DataSeed.Initialize(sp).GetAwaiter().GetResult();
            Log.Information("Startup DB seeding completed (attempt {Attempt}).", attempt);
            break;
        }
        catch (Exception ex)
        {
            if (attempt >= maxAttempts)
            {
                Log.Fatal(ex, "Database not reachable after {Attempts} attempts; aborting startup.", attempt);
                throw;
            }
            Log.Warning(ex,
                "Database not ready on startup (attempt {Attempt}/{Max}); retrying in {Delay}s.",
                attempt, maxAttempts, delay.TotalSeconds);
            Thread.Sleep(delay);
        }
    }
}

app.UseForwardedHeaders();

app.UseHttpsRedirection();

app.UseCors();

// The frontend uses IdentityController's JWT endpoints. Do not expose the separate
// built-in /login and /refresh flows, which do not enforce our account/session policy.
app.UseAuthentication();
app.UseMiddleware<rab.Api.Services.OrganizationScopeMiddleware>();
app.UseAuthorization();

// Hangfire dashboard at /hangfire. Auth filter requires authenticated Admin
// (loopback access without a token is allowed in Development only).
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireDashboardAuthFilter() },
    DashboardTitle = "ROFIMS — Background Jobs",
    DisplayStorageConnectionString = false,
    IgnoreAntiforgeryToken = true
});

// Daily defensive sweeper: 02:00 Asia/Dhaka = 20:00 UTC. Re-runs any
// ScheduledStatusJob row that should have fired but is still Scheduled
// (API down on trigger day, Hangfire job exhausted retries, etc.). Idempotent.
RecurringJob.AddOrUpdate<IScheduledStatusJobSweeper>(
    "scheduled-status-sweeper",
    sweeper => sweeper.SweepAsync(null),
    "0 20 * * *",
    new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc });

// Daily defensive notice-expiry sweep: 02:30 Asia/Dhaka = 20:30 UTC. Deactivates
// any still-active notice past its ExpireDate (missed/failed per-notice jobs).
RecurringJob.AddOrUpdate<Handler.Notice.INoticeExpirySweepJob>(
    "notice-expiry-sweep",
    job => job.SweepAsync(null),
    "30 20 * * *",
    new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc });

// Daily face-search-history cleanup: 01:00 Asia/Dhaka = 19:00 UTC. Deletes
// rows older than FaceSearchHistory:RetentionDays (default 30) to bound storage.
RecurringJob.AddOrUpdate<Handler.FaceSearch.IFaceSearchHistoryCleanupJob>(
    "face-search-history-cleanup",
    job => job.PurgeAsync(null),
    "0 19 * * *",
    new RecurringJobOptions { TimeZone = TimeZoneInfo.Utc });

app.MapControllers();
app.MapHub<rab.Api.Hubs.ChatHub>("/rab/hubs/chat");
app.MapHub<rab.Api.Hubs.MetricsHub>("/rab/hubs/metrics");

app.MapHealthChecks("/HealthCheck");

app.Run();
