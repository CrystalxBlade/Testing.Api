using Testing.Api.Dto;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<TestingDto> games = [
    new(1,
    "Tekken 8", 
    "Fighting", 
    50.28M, 
    new DateOnly(2024, 5, 16)),
    new(2,
    "GTA V", 
    "RPG", 
    1.2M, 
    new DateOnly(2013, 2, 12)),
    new(3,
    "Call of Duty", 
    "RPG", 
    69M, 
    new DateOnly(2010, 7, 10)),
];

app.MapGet("games", () => games);

app.MapGet("games/{id}", (int id) =>
games.Find(games => games.Id == id));

app.Run();
