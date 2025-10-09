using Microsoft.EntityFrameworkCore;
using EFCar.Data.Db;
using EFCar.ApiService;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddDbContextPool<AppDb>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ef-car-local")));

var app = builder.Build();

app.MapDefaultEndpoints();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDb>();
    db.Database.Migrate();
}

app.MapGet("/", () => "EFCar API Service");

app.MapPost("/seed-db", async (AppDb db) =>
{
    await db.VehicleMakes.ExecuteDeleteAsync();
    await db.Parts.ExecuteDeleteAsync();

    SeedData.AddSeedData(db);
    await db.SaveChangesAsync();

    return Results.Ok("Database seeded successfully");
});

app.Run();