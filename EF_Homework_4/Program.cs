using System.Text;
using EF_Homework_4.Data;
using EF_Homework_4.Models;
using Microsoft.EntityFrameworkCore;
Console.OutputEncoding = Encoding.UTF8;
using GameDbContext db = new();

db.Database.EnsureDeleted();
db.Database.EnsureCreated();

if (!db.Countries.Any())
{
    var poland = new Country { Name = "Poland" };
    var sweden = new Country { Name = "Sweden" };
    var usa = new Country { Name = "USA" };

    db.Countries.AddRange(poland, sweden, usa);
    db.SaveChanges();

    var cdpr = new Studio
    {
        Name = "CD Projekt Red",
        City = "Warsaw",
        CountryId = poland.Id
    };

    var mojang = new Studio
    {
        Name = "Mojang",
        City = "Stockholm",
        CountryId = sweden.Id
    };

    var blizzard = new Studio
    {
        Name = "Blizzard",
        City = "Irvine",
        CountryId = usa.Id
    };

    db.Studios.AddRange(cdpr, mojang, blizzard);
    db.SaveChanges();

    db.Games.AddRange(
        new Game
        {
            Name = "The Witcher 3",
            Style = "RPG",
            IsMultiplayer = false,
            SoldCopies = 50,
            StudioId = cdpr.Id
        },
        new Game
        {
            Name = "Cyberpunk 2077",
            Style = "RPG",
            IsMultiplayer = false,
            SoldCopies = 30,
            StudioId = cdpr.Id
        },
        new Game
        {
            Name = "Minecraft",
            Style = "Sandbox",
            IsMultiplayer = true,
            SoldCopies = 300,
            StudioId = mojang.Id
        },
        new Game
        {
            Name = "Overwatch",
            Style = "Shooter",
            IsMultiplayer = true,
            SoldCopies = 25,
            StudioId = blizzard.Id
        },
        new Game
        {
            Name = "Diablo 4",
            Style = "RPG",
            IsMultiplayer = true,
            SoldCopies = 20,
            StudioId = blizzard.Id
        }
    );

    db.SaveChanges();
}

Console.WriteLine("Кількість однокористувацьких");

Console.WriteLine(
    db.Games.Count(g => !g.IsMultiplayer));

Console.WriteLine("\nКількість багатокористувацьких");

Console.WriteLine(
    db.Games.Count(g => g.IsMultiplayer));

Console.WriteLine("\nГра з максимумом продажів стилю RPG");

var bestRpg = db.Games
    .Where(g => g.Style == "RPG")
    .OrderByDescending(g => g.SoldCopies)
    .FirstOrDefault();

Console.WriteLine(bestRpg?.Name);

Console.WriteLine("\nТоп 5 RPG");

foreach (var game in db.Games
             .Where(g => g.Style == "RPG")
             .OrderByDescending(g => g.SoldCopies)
             .Take(5))
{
    Console.WriteLine(game.Name);
}

Console.WriteLine("\nТоп 5 RPG з найменшими продажами");

foreach (var game in db.Games
             .Where(g => g.Style == "RPG")
             .OrderBy(g => g.SoldCopies)
             .Take(5))
{
    Console.WriteLine(game.Name);
}

Console.WriteLine("\nПовна інформація про ігри");

foreach (var game in db.Games
             .Include(g => g.Studio)
             .ThenInclude(s => s.Country))
{
    Console.WriteLine(
        $"{game.Name} | {game.Style} | {game.SoldCopies} | {game.Studio.Name} | {game.Studio.City} | {game.Studio.Country.Name}");
}

Console.WriteLine("\nСтудія та найпопулярніший стиль");

foreach (var studio in db.Studios.Include(s => s.Games))
{
    var style = studio.Games
        .GroupBy(g => g.Style)
        .OrderByDescending(g => g.Count())
        .FirstOrDefault();

    Console.WriteLine(
        $"{studio.Name} - {style?.Key}");
}

var newStudio = new Studio
{
    Name = "Valve",
    City = "Bellevue",
    CountryId = db.Countries.First().Id
};

if (!db.Studios.Any(s => s.Name == newStudio.Name))
{
    db.Studios.Add(newStudio);
    db.SaveChanges();
}

var studioForUpdate = db.Studios
    .FirstOrDefault(s => s.Name == "Valve");

if (studioForUpdate != null)
{
    studioForUpdate.Name = "Valve Corporation";
    studioForUpdate.City = "Seattle";

    db.SaveChanges();
}

var studioForDelete = db.Studios
    .FirstOrDefault(s => s.Name == "Valve Corporation");

if (studioForDelete != null)
{
    Console.WriteLine("Видалити студію? y/n");

    if (Console.ReadLine()?.ToLower() == "y")
    {
        db.Studios.Remove(studioForDelete);
        db.SaveChanges();
    }
}

var newGame = new Game
{
    Name = "Half-Life",
    Style = "Shooter",
    IsMultiplayer = false,
    SoldCopies = 15,
    StudioId = db.Studios.First().Id
};

if (!db.Games.Any(g => g.Name == newGame.Name))
{
    db.Games.Add(newGame);
    db.SaveChanges();
}

var gameForUpdate = db.Games
    .FirstOrDefault(g => g.Name == "Half-Life");

if (gameForUpdate != null)
{
    gameForUpdate.Style = "FPS";
    gameForUpdate.SoldCopies = 20;

    db.SaveChanges();
}

var gameForDelete = db.Games
    .FirstOrDefault(g => g.Name == "Half-Life");

if (gameForDelete != null)
{
    db.Games.Remove(gameForDelete);
    db.SaveChanges();
}