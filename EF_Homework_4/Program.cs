using EF_Homework_4.Data;

var factory = new GameDbContextFactory();
using var db = factory.CreateDbContext(args);

db.Database.EnsureDeleted();
db.Database.EnsureCreated();

Console.WriteLine("База даних створена успішно!");