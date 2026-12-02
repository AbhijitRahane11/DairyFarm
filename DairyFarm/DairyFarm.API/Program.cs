using DairyFarm.API.Configuration;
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


builder.Services.AddScoped<IPersonRepository, PersonRepository>();

builder.Services.AddScoped<IPersonService, PersonService>();

builder.Services.AddScoped<IPasswordHashService, PasswordHashService>();

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));






builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();




var jwrSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>() ?? throw new InvalidOperationException("JWT settings are missing");

var keyBytes = Convert.FromBase64String(jwrSettings.SecretKey);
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
            ValidIssuer = jwrSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = jwrSettings.Audience,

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

        bool isConnected = await dbContext.Database.CanConnectAsync();

        if (isConnected)
        {
            app.Logger.LogInformation(
                "Successfully connected to Azure SQL Database.");
        }
        else
        {
            app.Logger.LogError(
                "Unable to connect to Azure SQL Database.");
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogError(
            ex,
            "Database connection failed.");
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
