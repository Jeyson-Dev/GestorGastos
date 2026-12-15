using Microsoft.AspNetCore.Mvc;
using Application.DTOs.Auth;
using Application.Interfaces.Services;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // esto genera la ruta base: api/Auth
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST api/Auth/registro
        [HttpPost("registro")]
        public async Task<IActionResult> Registrar([FromBody] RegistroUsuarioDto dto)
        {
            var resultado = await _authService.RegistrarAsync(dto);
            return Ok(resultado);
        }

        // POST api/Auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var resultado = await _authService.LoginAsync(dto);
            return Ok(resultado);
        }
    }
}
