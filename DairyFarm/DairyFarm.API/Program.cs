//using DairyFarm.API.Configuration;
using DairyFarm.Application.Configuration;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Application.Interfaces.Services;
using DairyFarm.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using DairyFarm.Application.Services;
using DairyFarm.Infrastructure.Repositories;
using DairyFarm.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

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


builder.Services.AddOptions<BootstrapAdminSettings>()
    .BindConfiguration(BootstrapAdminSettings.SectionName)
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.Secret) && settings.Secret.Length >= 32, "Admin bootstrap secret  is missing or invalid.")
    .ValidateOnStart();


builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

builder.Services.Configure<AuthenticationSettings>(builder.Configuration.GetSection("AuthenticationSettings"));




builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();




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
    });
builder.Services.AddAuthorization();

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
