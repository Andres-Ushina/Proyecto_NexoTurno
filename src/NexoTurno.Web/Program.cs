using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authorization;
using NexoTurno.Application.Tenancy;
using NexoTurno.Web.Authorization;
using NexoTurno.Domain.Enums;
using NexoTurno.Application.Identity;
using NexoTurno.Infrastructure.Identity;
using NexoTurno.Infrastructure.Persistence;
using NexoTurno.Web.Middleware;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Postgres");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "PostgreSQL connection string is missing. Configure ConnectionStrings:Postgres in user secrets or environment variables.");
}

builder.Services.AddScoped<TenantContext>();
builder.Services.AddScoped<ITenantContext>(services => services.GetRequiredService<TenantContext>());
builder.Services.AddScoped<ITenantContextInitializer>(services => services.GetRequiredService<TenantContext>());
builder.Services.AddDbContext<NexoTurnoDbContext>(options => options.UseNpgsql(connectionString));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedEmail = false;
        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        options.Lockout.AllowedForNewUsers = true;
    })
    .AddEntityFrameworkStores<NexoTurnoDbContext>()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<SpanishIdentityErrorDescriber>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "NexoTurno.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.LoginPath = "/cuenta/iniciar-sesion";
    options.AccessDeniedPath = "/cuenta/acceso-denegado";
});

builder.Services.AddScoped<IAuthorizationHandler, TenantRoleAuthorizationHandler>();
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PlatformAdministrator", policy => policy.RequireRole("PlatformAdmin"));
    options.AddPolicy("TenantMember", policy => policy.AddRequirements(
        new TenantRoleRequirement(Enum.GetValues<TenantMembershipRole>())));
    options.AddPolicy("TenantOwner", policy => policy.AddRequirements(
        new TenantRoleRequirement([TenantMembershipRole.Owner])));
    options.AddPolicy("TenantAdministrator", policy => policy.AddRequirements(
        new TenantRoleRequirement([TenantMembershipRole.Owner, TenantMembershipRole.Administrator])));
    options.AddPolicy("TenantStaff", policy => policy.AddRequirements(
        new TenantRoleRequirement([TenantMembershipRole.Owner, TenantMembershipRole.Administrator, TenantMembershipRole.Staff])));
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("account", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 12,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});
builder.Services.Configure<SmtpEmailOptions>(builder.Configuration.GetSection(SmtpEmailOptions.SectionName));
builder.Services.AddScoped<IAccountEmailSender, SmtpAccountEmailSender>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseRateLimiter();
app.UseAuthentication();
app.UseMiddleware<TenantResolutionMiddleware>();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

await using (var scope = app.Services.CreateAsyncScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    if (!await roleManager.RoleExistsAsync("PlatformAdmin"))
    {
        var roleResult = await roleManager.CreateAsync(new IdentityRole("PlatformAdmin"));
        if (!roleResult.Succeeded)
        {
            throw new InvalidOperationException("Could not initialize the platform administrator role.");
        }
    }

    var bootstrapAdminEmail = app.Configuration["Identity:BootstrapAdminEmail"];
    if (!string.IsNullOrWhiteSpace(bootstrapAdminEmail))
    {
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var bootstrapAdmin = await userManager.FindByEmailAsync(bootstrapAdminEmail.Trim());
        if (bootstrapAdmin is not null && !await userManager.IsInRoleAsync(bootstrapAdmin, "PlatformAdmin"))
        {
            var roleResult = await userManager.AddToRoleAsync(bootstrapAdmin, "PlatformAdmin");
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException("Could not assign the platform administrator role.");
            }
        }
    }
}

app.Run();
