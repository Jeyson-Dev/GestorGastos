using Microsoft.AspNetCore.Mvc;
using Application.DTOs.MetodoPago;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MetodosPagoController : ControllerBase
    {
        private readonly IMetodoPagoService _metodoPagoService;

        public MetodosPagoController(IMetodoPagoService metodoPagoService)
        {
            _metodoPagoService = metodoPagoService;
        }

        private int ObtenerUsuarioId()
            => int.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        // GET api/MetodosPago
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var metodos = await _metodoPagoService.ObtenerPorUsuarioAsync(ObtenerUsuarioId());
            return Ok(metodos);
        }

        // POST api/MetodosPago
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] MetodoPagoRequestDto dto)
        {
            var creado = await _metodoPagoService.CrearAsync(dto, ObtenerUsuarioId());
            return Ok(creado);
        }

        // PUT api/MetodosPago/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] MetodoPagoRequestDto dto)
        {
            await _metodoPagoService.ActualizarAsync(id, dto, ObtenerUsuarioId());
            return NoContent();
        }

        // DELETE api/MetodosPago/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _metodoPagoService.EliminarAsync(id, ObtenerUsuarioId());
            return NoContent();
        }
    }
}
