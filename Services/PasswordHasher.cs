using System;
using System.Security.Cryptography;

namespace ITAssetManagement.Services;

/// <summary>
/// PBKDF2-хэширование паролей с индивидуальной солью на пользователя.
/// Пароли в открытом виде нигде не хранятся и не логируются.
/// </summary>
public static class PasswordHasher
{
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const int Iterations = 100_000;

    public static string GenerateSalt()
    {
        var bytes = RandomNumberGenerator.GetBytes(SaltSize);
        return Convert.ToBase64String(bytes);
    }

    public static string Hash(string password, string saltBase64)
    {
        var salt = Convert.FromBase64String(saltBase64);
        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
        var key = pbkdf2.GetBytes(KeySize);
        return Convert.ToBase64String(key);
    }

    public static bool Verify(string password, string saltBase64, string expectedHash)
    {
        var actual = Hash(password, saltBase64);
        return CryptographicOperations.FixedTimeEquals(
            Convert.FromBase64String(actual),
            Convert.FromBase64String(expectedHash));
    }
}
