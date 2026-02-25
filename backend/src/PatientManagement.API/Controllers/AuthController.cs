// AuthController.cs — Handles user registration and login.
//
// WHAT'S A CONTROLLER?
// A controller is a class that receives HTTP requests and returns HTTP responses.
// When someone sends a POST request to /api/auth/login, ASP.NET Core routes
// that request to the Login() method in this controller.
//
// The [ApiController] attribute enables:
// - Automatic model validation (returns 400 if request body is invalid)
// - Automatic [FromBody] binding (parses JSON request body into C# objects)
// - Problem details responses for errors

using Microsoft.AspNetCore.Mvc;
using PatientManagement.Application.DTOs;
using PatientManagement.Application.Services;

namespace PatientManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]  // The URL path. [controller] is replaced with "auth" (from "AuthController")
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        // Constructor injection: ASP.NET's DI container provides the IAuthService.
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST /api/auth/register
        // Creates a new user account and returns a JWT token.
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto dto)
        {
            try
            {
                var result = await _authService.RegisterAsync(dto);
                // 201 Created — the standard HTTP status for "resource created successfully"
                return CreatedAtAction(nameof(Register), result);
            }
            catch (ArgumentException ex)
            {
                // 400 Bad Request — the client sent invalid data
                return BadRequest(new ApiErrorResponse { Message = ex.Message });
            }
        }

        // POST /api/auth/login
        // Verifies credentials and returns a JWT token.
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            if (result == null)
            {
                // 401 Unauthorized — credentials were wrong
                return Unauthorized(new ApiErrorResponse { Message = "Invalid email or password." });
            }

            // 200 OK — here's your token, you're logged in!
            return Ok(result);
        }
    }
}
