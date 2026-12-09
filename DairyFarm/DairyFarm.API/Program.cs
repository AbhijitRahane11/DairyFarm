//using DairyFarm.API.Configuration;
using DairyFarm.Application.Configuration;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Application.Interfaces.Services;
using DairyFarm.Application.Services;
using DairyFarm.Infrastructure.Authentication;
using DairyFarm.Infrastructure.Data;
using DairyFarm.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Globalization;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<DairyFarmDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DairyFarmConnection")));

//People
builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<IPersonService, PersonService>();

//Password hasing
builder.Services.AddScoped<IPasswordHashService, PasswordHashService>();

//JWT Token
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

//Authentication
builder.Services.AddScoped<IAuthenticationRepository, AuthenticationRepository>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

//Admin Bootstrap
builder.Services.AddScoped<IAdminBootstrapRepository, AdminBootstrapRepository>();
builder.Services.AddScoped<IAdminBootstrapService, AdminBootstrapService>();

//Password Change
builder.Services.AddScoped<IPasswordChangeRepository, PasswordChangeRepository>();
builder.Services.AddScoped<IPasswordChangeService, PasswordChangeService>();

//Account 
builder.Services.AddScoped<IUserAccountRepository, UserAccountRepository>();
builder.Services.AddScoped<IUserAccountService, UserAccountService>();


builder.Services.AddScoped<ICollectorRepository, CollectorRepository>();
builder.Services.AddScoped<ICollectorService, CollectorService>();

builder.Services.AddScoped<IFarmerRepository, FarmerRepository>();
builder.Services.AddScoped<IFarmerService, FarmerService>();

// Milk Collection Management
builder.Services.AddScoped<IMilkCollectionRepository, MilkCollectionRepository>();
builder.Services.AddScoped<IMilkCollectionService, MilkCollectionService>();

// Application Settings Management
builder.Services.AddScoped<IApplicationSettingRepository, ApplicationSettingRepository>();
builder.Services.AddScoped<IApplicationSettingService, ApplicationSettingService>();


builder.Services.AddOptions<BootstrapAdminSettings>()
    .BindConfiguration(BootstrapAdminSettings.SectionName)
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.Secret) && settings.Secret.Length >= 32, "Admin bootstrap secret  is missing or invalid.")
    .ValidateOnStart();


builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

builder.Services.Configure<AuthenticationSettings>(builder.Configuration.GetSection("AuthenticationSettings"));




builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT access token."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});


var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>() ?? throw new InvalidOperationException("JWT settings are missing");
if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey))
{
    throw new InvalidOperationException("JWT SecretKey is missing.");
}

var keyBytes = Convert.FromBase64String(jwtSettings.SecretKey);
if (keyBytes.Length < 32)
{
    throw new InvalidOperationException("Jwt secret key must contain at least 32 bytes.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

            ValidateLifetime = true,
            RequireExpirationTime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };

        // Validate SecurityStamp against Azure SQL.
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                // Step 1: Read AppUserId from JWT.
                string? appUserIdValue =
                    context.Principal?
                    .FindFirst(ClaimTypes.NameIdentifier)?.Value;

                // Step 2: Read SecurityStamp from JWT.
                string? securityStampValue =
                    context.Principal?
                    .FindFirst("securityStamp")?.Value;

                // Step 3: Validate claim values.
                if (!int.TryParse(
                        appUserIdValue,
                        NumberStyles.None,
                        CultureInfo.InvariantCulture,
                        out int appUserId) ||
                    appUserId <= 0 ||
                    !Guid.TryParse(
                        securityStampValue,
                        out Guid tokenSecurityStamp))
                {
                    context.Fail("Invalid authentication token.");
                    return;
                }

                // Step 4: Get database context.
                var dbContext = context.HttpContext
                    .RequestServices
                    .GetRequiredService<DairyFarmDbContext>();

                // Step 5: Compare JWT SecurityStamp with Azure SQL.
                bool isValidSession = await dbContext.AppUsers
                    .AsNoTracking()
                    .AnyAsync(user =>
                        user.AppUserId == appUserId &&
                        user.IsActive &&
                        user.SecurityStamp == tokenSecurityStamp,
                        context.HttpContext.RequestAborted);

                // Step 6: Reject invalid or expired account sessions.
                if (!isValidSession)
                {
                    context.Fail(
                        "Your session is no longer valid. Please log in again.");
                }
            }
        };
    });




builder.Services.AddAuthorization(options =>
{
    // User must complete initial password change.
    options.AddPolicy("PasswordChanged", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("mustChangePassword", "false");
    });

    // Only Admin can access.
    options.AddPolicy("AdminOnly", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("mustChangePassword", "false");
        policy.RequireRole("Admin");
    });

    // Admin and Collector can access.
    options.AddPolicy("AdminOrCollector", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("mustChangePassword", "false");
        policy.RequireRole("Admin", "Collector");
    });

    // Only Farmer can access.
    options.AddPolicy("FarmerOnly", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("mustChangePassword", "false");
        policy.RequireRole("Farmer");
    });

    // Only Customer can access.
    options.AddPolicy("CustomerOnly", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("mustChangePassword", "false");
        policy.RequireRole("Customer");
    });
    // Only Collectors can create or assign Farmers.
    options.AddPolicy("CollectorOnly", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("mustChangePassword", "false");
        policy.RequireRole("Collector");
    });
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    try
    {
        var dbContext = scope.ServiceProvider
            .GetRequiredService<DairyFarmDbContext>();

        await dbContext.Database.OpenConnectionAsync();

        app.Logger.LogInformation(
            "Successfully connected to Azure SQL Database.");

        await dbContext.Database.CloseConnectionAsync();
    }
    catch (Exception ex)
    {
        app.Logger.LogError(
            ex,
            "Azure SQL Database connection failed.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
