using Application.DTOs.Login.Request;
using Application.Interfaces;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace web.API.Controller
{
    [ApiController]
    [Route("api/auth")]
    //[EnableCors("MyCors")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService) => _authService = authService;
        
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var response = await _authService.LoginAsync(request);

            if (response == null)
                return Unauthorized(new { mensaje = "Credenciales incorrectas" });

            return Ok(response);
        }
    }
}
