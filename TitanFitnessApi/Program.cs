using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Identity;
using TitanFitnessApi.Access;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TitanFitnessApi;
using TitanFitnessApi.Data;
using TitanFitnessApi.Services;
using TitanFitnessApi.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);
builder.AddPortalDatabase();
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedEmail = true;
    options.Password.RequiredLength = 10;
    options.User.RequireUniqueEmail = true;
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
})
    .AddEntityFrameworkStores<AppDBContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.Zero);
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddPolicy("access", http => RateLimitPartition.GetFixedWindowLimiter(
        http.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 20, Window = TimeSpan.FromMinutes(1) }));
});
builder.Services.AddScoped<ManagerAccess>();
if (builder.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(builder.Configuration["RESEND_API_KEY"]))
{
    builder.Services.AddScoped<IVerificationMail, VerificationMail>();
}
else
{
    builder.Services.AddHttpClient<IVerificationMail, ResendVerificationMail>(client =>
        client.Timeout = TimeSpan.FromSeconds(10))
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
}

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "TitanFitness.Session";
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    if (!builder.Environment.IsDevelopment())
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});
builder.Services.AddScoped<ManagerAccounts>();
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Staff", policy => policy.RequireAuthenticatedUser().RequireClaim("portal", "manager")
        .RequireAssertion(ctx => !ctx.User.HasClaim(c => c.Type == ManagerAccounts.DisabledClaim)));
    options.AddPolicy(ManagerAccounts.OwnerPolicy, policy => policy.RequireAuthenticatedUser()
        .RequireAssertion(ctx => ManagerAccounts.IsOwner(builder.Configuration, ctx.User.Identity?.Name)));
});
builder.Services.AddProblemDetails();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<PlanDetailsService>();
builder.Services.AddScoped<TrainerDirectory>();
builder.Services.AddScoped<TrainerDetailsService>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<FreezeService>();
builder.Services.AddScoped<MemberDirectory>();
builder.Services.AddScoped<MemberProfileService>();
builder.Services.AddScoped<CheckInService>();
builder.Services.AddScoped<ClassSchedule>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<WorkspaceService>();
builder.Services.AddScoped<ClassDetailsService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddControllers(options => options.Filters.Add<TitanFitnessApi.PortalExceptionFilter>());
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseExceptionHandler();
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        context.Response.Headers.CacheControl = "no-store";
        // The same-origin SPA sends this header. Cross-origin forms cannot add it.
        if (!HttpMethods.IsGet(context.Request.Method) && context.Request.Headers["X-Titan-Client"] != "portal")
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }
    }
    await next();
});
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers().RequireAuthorization("Staff");

app.Run();
