using System;
using System.Linq;
using ITAssetManagement.Models;

namespace ITAssetManagement.Services;

public class AuthResult
{
    public bool Success { get; init; }
    public string? Error { get; init; }
    public User? User { get; init; }
}

public class AuthService
{
    private readonly UserRepository _repo = new();

    public User? CurrentUser { get; private set; }

    public AuthResult Login(string username, string password)
    {
        var users = _repo.LoadAll();
        var user = users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

        if (user is null)
        {
            AppLogger.Instance.Warn($"Неудачная попытка входа: пользователь '{username}' не найден.");
            return new AuthResult { Success = false, Error = "Неверный логин или пароль." };
        }
        if (!user.IsActive)
        {
            AppLogger.Instance.Warn($"Попытка входа заблокированного пользователя '{username}'.");
            return new AuthResult { Success = false, Error = "Учётная запись отключена. Обратитесь к администратору." };
        }
        if (!PasswordHasher.Verify(password, user.Salt, user.PasswordHash))
        {
            AppLogger.Instance.Warn($"Неудачная попытка входа: неверный пароль для '{username}'.");
            return new AuthResult { Success = false, Error = "Неверный логин или пароль." };
        }

        user.LastLogin = DateTime.Now;
        _repo.SaveAll(users);
        CurrentUser = user;
        AppLogger.Instance.Audit(user.Username, "Login", "Успешный вход в систему");
        return new AuthResult { Success = true, User = user };
    }

    public void Logout()
    {
        if (CurrentUser != null)
            AppLogger.Instance.Audit(CurrentUser.Username, "Logout", "Выход из системы");
        CurrentUser = null;
    }
}
