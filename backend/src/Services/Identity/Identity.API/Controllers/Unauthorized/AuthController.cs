using HolidAI.Services.Identity.API.Controllers.Base;
using HolidAI.Services.Identity.Application.Interfaces;
using HolidAI.Services.Identity.Application.Models;
using HolidAI.Services.Identity.Application.Users.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using LoginRequest = HolidAI.Services.Identity.Application.Models.LoginRequest;

namespace HolidAI.Services.Identity.API.Controllers.Unauthorized;

public class AuthController(IMediator mediator, IIdentityService identityService) : BaseController
{
    [HttpPost("register")]
    public async Task<CreateUser.Response> Register([FromBody] CreateUser.Command request, CancellationToken cancellationToken) 
        => await mediator.Send(request, cancellationToken);
    
    [HttpPost("login")]
    public async Task<TokenModel> Login([FromBody] LoginRequest loginRequest, CancellationToken cancellationToken) 
        => await identityService.GetToken(loginRequest, cancellationToken);
    
}
