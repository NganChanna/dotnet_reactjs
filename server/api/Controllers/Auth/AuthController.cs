using api.Dtos;
using api.Dtos.Auth;
using api.Models;
using api.Services.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService service) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> RegisterUser(RegisterDto registerUser)
        {
            var registerNewUser = await service.RegisterUserAsync(registerUser);
            return CreatedAtAction(nameof(RegisterUser), registerNewUser);
        }
    }
}
