using HolidAI.Services.Identity.Application.Models;

namespace HolidAI.Services.Identity.Application.Interfaces;

public interface IIdentityService
{
    Task<TokenModel> GetToken(LoginRequest request, CancellationToken cancellationToken);
}