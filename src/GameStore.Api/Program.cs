using System.Diagnostics.CodeAnalysis;
using GameStore.Api.Data;
using GameStore.Api.Features.Games;
using GameStore.Api.Features.Genres;

var builder = WebApplication.CreateBuilder(args);

var connString = builder.Configuration.GetConnectionString("GameStore");

builder.Services.AddSqlite<GameStoreContext>(connString);

//using efc but keep for learning purposes
//builder.Services.AddSingleton<GameStoreData>();
//builder.Services.AddTransient<GameDataLogger>();

builder.Services.AddValidation();

var app = builder.Build();

app.MapGames();
app.MapGenres();
await app.InitializeDb();

app.Run();

