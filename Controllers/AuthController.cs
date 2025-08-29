using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.DTOs;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Sign in with email and password
        /// </summary>
        /// <param name="signInDto">Sign in credentials</param>
        /// <returns>JWT token and user information</returns>
        [HttpPost("sign-in")]
        public async Task<ActionResult<SignInResponseDto>> SignIn(SignInDto signInDto)
        {
            try
            {
                var result = await _userService.SignInAsync(signInDto);
                if (result == null)
                {
                    return Unauthorized(new { error = "Invalid email or password" });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Internal server error", message = ex.Message });
            }
        }
    }
}
