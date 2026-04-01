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
            try
            {
                var registerNewUser = await service.RegisterUserAsync(registerUser);
                return CreatedAtAction(nameof(RegisterUser), registerNewUser);
            }
            catch(InvalidOperationException ex)
            {
               return Conflict(new { message = ex.Message});
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Something went wrong."});
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> LoginUser(LoginDto loginUser)
        {
            try
            {
                var login = await service.LoginAsync(loginUser);
                return Ok(login);
            }
            catch(UnauthorizedAccessException)
            {
                return Unauthorized(new { message = "Invalid email or Password"});   
            }
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<AuthResponseDto>> RefreshToken(RefreshTokenRequestDto request)
        {
            try
            {
                var result = await service.RefreshTokenAsync(request.RefreshToken!);
                return Ok(result);
            }catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message});
            }
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(RefreshTokenRequestLogout request)
        {
            try
            {
                await service.LogoutAsync(request.RefreshToken!);
                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message});
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Something went wrong."});
            }
        }
    }
}
