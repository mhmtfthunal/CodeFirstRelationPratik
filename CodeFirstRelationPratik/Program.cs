using CodeFirstRelationPratik.Data;
using CodeFirstRelationPratik.Models;
using Microsoft.EntityFrameworkCore;

// Migration'ları otomatik uygula
using var context = new PatikaSecondDbContext();
context.Database.Migrate();

// Basit seed (yoksa ekle)
if (!context.Users.Any())
{
    var user = new User
    {
        Username = "mfatihkan",
        Email = "mehmet@domain.com",
        Posts = new List<Post>
        {
            new Post { Title = "İlk Gönderim", Content = "Code First Relation süper gidiyor!" },
            new Post { Title = "EF Core Notları", Content = "One-to-many kurulumunu tamamladım." }
        }
    };

    context.Users.Add(user);
    context.SaveChanges();
}

// Okuma: Kullanıcıları ve postlarını getir
var usersWithPosts = context.Users
    .Include(u => u.Posts)
    .ToList();

foreach (var u in usersWithPosts)
{
    Console.WriteLine($"User: {u.Username} ({u.Email})");
    foreach (var p in u.Posts)
    {
        Console.WriteLine($"  - Post #{p.Id}: {p.Title} | UserId={p.UserId}");
    }
}
