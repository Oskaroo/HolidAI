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

    public string Username { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string Salt { get; private set; }
    public UserRole Role { get; private set; }
    public Address Address { get; private set; }
}

