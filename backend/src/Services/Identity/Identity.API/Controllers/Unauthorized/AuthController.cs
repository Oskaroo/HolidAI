using HolidAI.Services.Identity.API.Controllers.Base;
using HolidAI.Services.Identity.Application.Commons.Models;
using HolidAI.Services.Identity.Application.Interfaces;
using HolidAI.Services.Identity.Application.Users.Commands;
using Microsoft.AspNetCore.Mvc;

namespace HolidAI.Services.Identity.API.Controllers.Unauthorized;

public class AuthController(IIdentityService identityService) : BaseController
{
    [HttpPost("register")]
    public async Task<CreateUser.Response> Register([FromBody] CreateUser.Command request, CancellationToken cancellationToken) 
        => await Mediator.Send(request, cancellationToken);
    
    [HttpPost("login")]
    public async Task<TokenModel> Login([FromBody] LoginRequest loginRequest, CancellationToken cancellationToken) 
        => await identityService.GetToken(loginRequest, cancellationToken);
    
}
