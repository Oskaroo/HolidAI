using System.Security.Cryptography;
using System.Text;
using HolidAI.Services.Identity.Application.Interfaces;

namespace HolidAI.Services.Identity.Infrastructure.Services;

public sealed class PasswordHasher : IPasswordHasher
{
    private const byte SaltSizeBytes = 32;

    public (string Hash, string Salt) Hash(string password)
    {
        var salt = GetSalt();
        var hash = ComputeHash(password, salt);
        return (hash, salt);
    }

    public bool Verify(string password, string hash, string salt)
    {
        var computed = ComputeHash(password, salt);
        return computed == hash;
    }

    private static string GetSalt()
    {
        var saltBytes = RandomNumberGenerator.GetBytes(SaltSizeBytes);
        return Convert.ToBase64String(saltBytes);
    }

    private static string ComputeHash(string password, string salt)
    {
        var bytes = Encoding.UTF8.GetBytes(password + salt);
        var hashBytes = SHA3_512.HashData(bytes);
        return Convert.ToBase64String(hashBytes);
    }
}
