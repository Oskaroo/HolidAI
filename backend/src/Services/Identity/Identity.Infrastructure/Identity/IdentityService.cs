using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HolidAI.Services.Identity.Application.Commons.Models;
using HolidAI.Services.Identity.Application.Interfaces;
using HolidAI.Services.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace HolidAI.Services.Identity.Infrastructure.Identity;

public class IdentityService(IApplicationDbContext dataContext, IOptions<AuthConfiguration> authConfig,
    IPasswordHasher passwordHasher) : IIdentityService
{
    public async Task<TokenModel> GetToken(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await dataContext.Users
            .SingleOrDefaultAsync(u => u.Email.ToLower().Trim() == request.Email.ToLower().Trim(), cancellationToken);

        if (user == null || !passwordHasher.Verify(request.Password, user.PasswordHash, user.Salt))
            throw new UnauthorizedAccessException();
        
        return GenerateToken(user, cancellationToken);
    }
    
    private TokenModel GenerateToken(User user, CancellationToken cancellationToken)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(authConfig.Value.Secret);

        var claims = new List<Claim>
        {
            new (ClaimTypes.NameIdentifier, user.Id.ToString()),
            new (ClaimTypes.Email, user.Email),
            new (ClaimTypes.Role, user.Role.ToString())
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddDays(30),
            Issuer = "holidai.com",
            SigningCredentials =
                new SigningCredentials(
                        new SymmetricSecurityKey(key), 
                        SecurityAlgorithms.HmacSha512Signature
                    )
        };
        
        var token = tokenHandler.CreateToken(tokenDescriptor);
        
        return new TokenModel
        {
            Token = tokenHandler.WriteToken(token)
        };
    }
}