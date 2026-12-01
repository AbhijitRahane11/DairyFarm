using DairyFarm.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddDbContext<DairyFarmDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DairyFarmConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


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



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
