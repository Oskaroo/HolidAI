using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HolidAI.Services.Identity.API.Controllers.Base;

[Produces("application/json")]
[ApiController]
[Route("api/[controller]")]
public class BaseController : ControllerBase
{
    private IMediator? mediator;
    
    protected IMediator Mediator => mediator ??= HttpContext.RequestServices.GetService<IMediator>();
}