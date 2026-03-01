using HolidAI.Services.Identity.Domain.Common;
using HolidAI.Services.Identity.Domain.Common.Enums;
using HolidAI.Services.Identity.Domain.Common.ValueObjects;

namespace HolidAI.Services.Identity.Domain.Entities;

public class User : BaseEntity
{
    private User(){ }
    public User(string username, string email, string passwordHash, string salt, 
        UserRole role, Address address)
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        PasswordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
        Salt = salt ?? throw new ArgumentNullException(nameof(salt));
        Role = role;
        Address = address;
    }

    public string Username { get; }
    public string Email { get; }
    public string PasswordHash { get; }
    public string Salt { get; }
    public UserRole Role { get; }
    public Address Address { get; }
}

