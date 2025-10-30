using Testing.Api.Dto;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<GameDto> games = [
    new(
        1, 
        "Tekken", 
        "Fighting", 
        20.45M, 
        new DateOnly(2024, 6, 15)),
    
    new(
        2, 
        "Call of Duty", 
        "Shooting", 
        80.71M, 
        new DateOnly(2008, 7, 10)),
    
    new(
        3, 
        "GTA V", 
        "RPG", 
        100.29M, 
        new DateOnly(2013, 4, 21))];

app.MapGet("games", () => games);

app.MapGet("games/{Id}", (int id) => games.Find(games => games.Id == id));

app.Run();
