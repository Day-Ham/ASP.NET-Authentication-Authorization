using JWTAuthDotNet9.Entitites;
using JWTAuthDotNet9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace JWTAuthDotNet9.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        public static User user = new();
        [HttpPost("register")]
        public ActionResult<User> Register(UserDTO request)
        {
            var hashPassword =  new PasswordHasher<User>().HashPassword(user, request.Password);

            user.Username = request.Username;
            user.PasswordHash = hashPassword;
            return Ok(user);
        }
        [HttpPost("login")]
        public ActionResult<string> Login(UserDTO request)
        {
            if(user.Username!= request.Username)
            {
                return BadRequest("User not found");
            }
            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash,request.Password) == PasswordVerificationResult.Failed)
            {
                return BadRequest("Wrong password");
            }
            string token = "success";
            return Ok(token);
        }
    }
}
