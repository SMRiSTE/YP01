using Microsoft.EntityFrameworkCore;
using ReadWriteApp.Data;
using ReadWriteApp.Models;

namespace ReadWriteApp.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    public User? CurrentUser { get; private set; }

    public AuthService(AppDbContext db) => _db = db;

    public async Task<bool> LoginAsync(string userName, string password)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.UserName == userName);
        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return false;
        CurrentUser = user;
        return true;
    }

    public async Task<(bool Success, string Error)> RegisterAsync(
        string userName, string displayName, string email, string password)
    {
        if (await _db.Users.AnyAsync(u => u.UserName == userName))
            return (false, "Логин уже занят");
        if (await _db.Users.AnyAsync(u => u.Email == email))
            return (false, "Email уже используется");

        var user = new User
        {
            UserName = userName,
            DisplayName = displayName,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = UserRole.Reader
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        CurrentUser = user;
        return (true, string.Empty);
    }

    // Перечитывает данные текущего пользователя из БД —
    // нужно после того как админ изменил роль или заморозил аккаунт
    public async Task RefreshCurrentUserAsync()
    {
        if (CurrentUser == null) return;
        var fresh = await _db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == CurrentUser.Id);
        if (fresh != null) CurrentUser = fresh;
    }

    public void Logout() => CurrentUser = null;
}
