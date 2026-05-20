using System.Windows;
using Microsoft.EntityFrameworkCore;
using ReadWriteApp.Data;
using ReadWriteApp.Models;
using ReadWriteApp.Services;
using ReadWriteApp.ViewModels;

namespace ReadWriteApp;

public partial class App : Application
{
    public static AppDbContext? Db { get; private set; }

    private async void Application_Startup(object sender, StartupEventArgs e)
    {
        Db = new AppDbContext();
        await Db.Database.MigrateAsync();
        await SeedAsync(Db);

        var authService = new AuthService(Db);
        var bookService = new BookService(Db);
        var listService = new ReadingListService(Db);
        var complaintService = new ComplaintService(Db);
        var adminService = new AdminService(Db);

        var mainVm = new MainViewModel(authService);
        var mainWindow = new MainWindow(mainVm, authService, bookService, listService, complaintService, adminService);
        mainWindow.Show();
    }

    private static async Task SeedAsync(AppDbContext db)
    {
        if (!await db.Users.AnyAsync())
        {
            db.Users.AddRange(
                new User
                {
                    UserName = "admin",
                    DisplayName = "Администратор",
                    Email = "admin@readwrite.ru",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Role = UserRole.Admin
                },
                new User
                {
                    UserName = "author1",
                    DisplayName = "Иван Петров",
                    Email = "author@readwrite.ru",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("author123"),
                    Role = UserRole.Author
                }
            );
            await db.SaveChangesAsync();

            var author = await db.Users.FirstAsync(u => u.UserName == "author1");
            db.Books.AddRange(
                new Book
                {
                    Title = "Путешествие в никуда",
                    Description = "Захватывающая история о приключениях в далёких мирах.",
                    Content = "Глава 1\n\nБыло раннее утро, когда Алекс открыл глаза и увидел незнакомый потолок...",
                    AuthorId = author.Id,
                    BookGenres = [new BookGenre { GenreId = 5 }, new BookGenre { GenreId = 1 }]
                },
                new Book
                {
                    Title = "Тайна старого замка",
                    Description = "Детективная история о загадочных событиях в древнем замке.",
                    Content = "Пролог\n\nЗамок стоял на вершине холма уже триста лет. Никто не знал что скрывается за его стенами.",
                    AuthorId = author.Id,
                    BookGenres = [new BookGenre { GenreId = 3 }, new BookGenre { GenreId = 2 }]
                }
            );
            await db.SaveChangesAsync();
        }
    }
}
