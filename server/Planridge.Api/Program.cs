using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using Planridge.Application.Overview;
using Planridge.Application.Projects;
using Planridge.Application.Search;
using Planridge.Application.WorkPackages;
using Planridge.Domain.Access;
using Planridge.Infrastructure.Access;
using Planridge.Infrastructure.Persistence;
using Planridge.Infrastructure.Hubs;
using Planridge.Infrastructure.Persistence.Entities;
using Planridge.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// The signing key is a secret, so it never lives in appsettings.json. Set it with user-secrets or the
// Jwt__Key environment variable. Development falls back to a random key that lasts until the next restart.
const int MinJwtKeyBytes = 32;
if (string.IsNullOrWhiteSpace(builder.Configuration["Jwt:Key"]) && builder.Environment.IsDevelopment())
{
    builder.Configuration["Jwt:Key"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
    Console.WriteLine("Jwt:Key is not set. Using a temporary key, so everyone is signed out when the API restarts.");
}
var jwtKey = builder.Configuration["Jwt:Key"] ?? string.Empty;
if (Encoding.UTF8.GetByteCount(jwtKey) < MinJwtKeyBytes)
    throw new InvalidOperationException($"Jwt:Key must be set to at least {MinJwtKeyBytes} bytes (environment variable Jwt__Key).");

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Planridge API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter: Bearer {token}"
    });
    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddPlanridgeDatabase(builder.Configuration);
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>();
builder.Services.AddProblemDetails();

builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = true;
})
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<PermissionService>();
builder.Services.AddScoped<DemoDataSeeder>();
builder.Services.AddScoped<OverviewQueries>();
builder.Services.AddScoped<SearchQueries>();
builder.Services.AddScoped<IProjectAccess, ProjectAccess>();

// Projects bounded-context use cases (Planridge.Application.Projects) — one class per operation.
builder.Services.AddScoped<ProjectQueries>();
builder.Services.AddScoped<CreateProject>();
builder.Services.AddScoped<UpdateProject>();
builder.Services.AddScoped<DeleteProject>();
builder.Services.AddScoped<AddProjectMember>();
builder.Services.AddScoped<UpdateProjectMemberRole>();
builder.Services.AddScoped<RemoveProjectMember>();

// WorkPackages bounded-context use cases (Planridge.Application.WorkPackages).
builder.Services.AddScoped<WorkPackageQueries>();
builder.Services.AddScoped<CreateWorkPackage>();
builder.Services.AddScoped<UpdateWorkPackage>();
builder.Services.AddScoped<MoveWorkPackage>();
builder.Services.AddScoped<UpdateWorkPackageStatus>();
builder.Services.AddScoped<UpdateWorkPackageSchedule>();
builder.Services.AddScoped<DeleteWorkPackage>();
builder.Services.AddScoped<AddWorkPackageComment>();
builder.Services.AddScoped<AddWorkPackageTimeEntry>();
builder.Services.AddSignalR();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };

    // SignalR's browser client can't attach an Authorization header to the
    // WebSocket upgrade request, so it passes the token via query string instead.
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        },
        // Every JWT carries a session id ("sid"). If that session was revoked
        // (e.g. "log out this device" from Active Sessions), reject the token
        // even though its signature and expiry are still otherwise valid.
        OnTokenValidated = async context =>
        {
            var sidClaim = context.Principal?.FindFirst("sid")?.Value;
            if (!Guid.TryParse(sidClaim, out var sessionId))
            {
                context.Fail("Missing session.");
                return;
            }

            var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            var session = await db.UserSessions.FindAsync(sessionId);
            if (session == null || session.IsRevoked)
            {
                context.Fail("Session revoked.");
                return;
            }

            if (DateTime.UtcNow - session.LastActiveAt > TimeSpan.FromMinutes(1))
            {
                session.LastActiveAt = DateTime.UtcNow;
                await db.SaveChangesAsync();
            }
        }
    };
});

builder.Services.AddAuthorization();

// Slows down password guessing: each client address gets a limited number of sign-in or sign-up attempts per minute.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, token) =>
        await context.HttpContext.Response.WriteAsJsonAsync(new { message = "Too many attempts. Try again in a minute." }, token);
    options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = context.RequestServices.GetRequiredService<IConfiguration>().GetValue("RateLimiting:AuthPerMinute", 10),
            Window = TimeSpan.FromMinutes(1),
        }));
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Use((context, next) =>
{
    context.Response.Headers.XContentTypeOptions = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    return next();
});

app.UseCors("Frontend");
app.UseRateLimiter();

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");
app.MapHub<CommentsHub>("/hubs/comments");
app.MapHub<NotificationsHub>("/hubs/notifications");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DatabaseSetup.PrepareAsync(db);
    await PermissionService.SeedDefaultsAsync(db);
    await scope.ServiceProvider.GetRequiredService<DemoDataSeeder>().SeedAsync(app.Configuration["Demo:Password"]);
}

app.Run();

/// <summary>Exposed so the integration tests can host the API.</summary>
public partial class Program;
