using Microsoft.AspNetCore.Authorization;

namespace HolidAI.Services.Identity.API.Controllers.Base;

[Authorize]
public class BaseAuthorizedController : BaseController
{
    
}