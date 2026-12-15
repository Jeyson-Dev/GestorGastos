using Microsoft.AspNetCore.Mvc;
using Application.DTOs.Presupuesto;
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
    public class PresupuestosController : ControllerBase
    {
        private readonly IPresupuestoService _presupuestoService;

        public PresupuestosController(IPresupuestoService presupuestoService)
        {
            _presupuestoService = presupuestoService;
        }

        private int ObtenerUsuarioId()
            => int.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var presupuestos = await _presupuestoService.ObtenerPorUsuarioAsync(ObtenerUsuarioId());
            return Ok(presupuestos);
        }

        [HttpGet("excedidos")]
        public async Task<IActionResult> ObtenerExcedidos([FromQuery] int mes, [FromQuery] int anio)
        {
            var excedidos = await _presupuestoService.ObtenerExcedidosAsync(ObtenerUsuarioId(), mes, anio);
            return Ok(excedidos);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] PresupuestoRequestDto dto)
        {
            var creado = await _presupuestoService.CrearAsync(dto, ObtenerUsuarioId());
            return Ok(creado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] PresupuestoRequestDto dto)
        {
            await _presupuestoService.ActualizarAsync(id, dto, ObtenerUsuarioId());
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _presupuestoService.EliminarAsync(id, ObtenerUsuarioId());
            return NoContent();
        }
    }
}
