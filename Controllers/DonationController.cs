using JWTAuthDotNet9.Servicies;
using Microsoft.AspNetCore.Mvc;

namespace JWTAuthDotNet9.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonationController(IAuthService authService) : ControllerBase
    {
        
    }
}
