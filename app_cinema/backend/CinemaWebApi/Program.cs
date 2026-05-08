using CinemaWebApi.Data;
using CinemaWebApi.Endpoints;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "CinemaWebApi";
    config.Version = "v1";
    config.Description = "API per la gestione di cinema, film, registi e proiezioni";
});

var connectionString = $"Server={Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost"};" +
                       $"Port={Environment.GetEnvironmentVariable("DB_PORT") ?? "3306"};" +
                       $"Database={Environment.GetEnvironmentVariable("DB_NAME") ?? "cinema_db"};" +
                       $"User={Environment.GetEnvironmentVariable("DB_USER") ?? "root"};" +
                       $"Password={Environment.GetEnvironmentVariable("DB_PASSWORD") ?? ""}";

var serverVersion = new MariaDbServerVersion(new Version(10, 5, 0));

builder.Services.AddDbContext<CinemaDbContext>(options =>
    options.UseMySql(connectionString, serverVersion)
);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CinemaDbContext>();
    db.Database.Migrate();
    await DataSeeder.SeedAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi(config => config.Path = "/swagger");
}

app.UseHttpsRedirection();

app.MapGroup("/registi").MapRegistiEndpoints();
app.MapGroup("/film").MapFilmEndpoints();
app.MapGroup("/cinema").MapCinemaEndpoints();
app.MapGroup("/proiezioni").MapProiezioniEndpoints();

app.Run();
