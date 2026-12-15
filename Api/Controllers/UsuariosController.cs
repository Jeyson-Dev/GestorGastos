using Microsoft.AspNetCore.Mvc;
using Application.DTOs.Usuario;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // requiere JWT válido para acceder a CUALQUIER endpoint de este controller
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        // Extrae el Id del usuario autenticado a partir del token JWT
        private int ObtenerUsuarioId()
        => int.Parse(User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!);

        [HttpPut("perfil")]
        public async Task<IActionResult> ActualizarPerfil([FromBody] ActualizarPerfilDto dto)
        {
            await _usuarioService.ActualizarPerfilAsync(ObtenerUsuarioId(), dto);
            return NoContent();
        }

        [HttpPut("password")]
        public async Task<IActionResult> CambiarPassword([FromBody] CambiarPasswordDto dto)
        {
            await _usuarioService.CambiarPasswordAsync(ObtenerUsuarioId(), dto);
            return NoContent();
        }
    }
}
