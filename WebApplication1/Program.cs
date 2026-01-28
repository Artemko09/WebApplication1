using WebApplication1.Data;
using WebApplication1.Dtos;
using WebApplication1.Endpoints;
using WebApplication1.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.AddGameStoreDb();

var app = builder.Build();

app.MapGamesEndpoints();
app.MapGenreEndpoints();

app.MigrateDb();
app.MapGet("/", () => Results.Redirect("/games"));

app.Run();    