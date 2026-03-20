namespace HelloAlpine.Models;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Todos.Any())
            return; // already seeded

        db.Todos.AddRange(
            new Todo { Title = "Learn ASP.NET MVC" },
            new Todo { Title = "Play with Alpine.js" },
            new Todo { Title = "Build a tiny todo app" }
        );

        db.SaveChanges();
    }
}