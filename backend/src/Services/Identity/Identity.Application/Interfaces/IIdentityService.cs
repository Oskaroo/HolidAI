using HolidAI.Services.Identity.Application.Commons.Models;

namespace HolidAI.Services.Identity.Application.Interfaces;

public interface IIdentityService
{
    Task<TokenModel> GetToken(LoginRequest request, CancellationToken cancellationToken);
}