using Microsoft.AspNetCore.Mvc;
using Application.DTOs.Gasto;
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
    public class GastosController : ControllerBase
    {
        private readonly IGastoService _gastoService;

        public GastosController(IGastoService gastoService)
        {
            _gastoService = gastoService;
        }

        private int ObtenerUsuarioId()
            => int.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        // GET api/Gastos/5
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var gasto = await _gastoService.ObtenerPorIdAsync(id, ObtenerUsuarioId());
            return Ok(gasto);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos([FromQuery] int? categoriaId, [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
        {
            var gastos = await _gastoService.ObtenerFiltradosAsync(ObtenerUsuarioId(), categoriaId, desde, hasta);
            return Ok(gastos);
        }

        // POST api/Gastos
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] GastoRequestDto dto)
        {
            var creado = await _gastoService.CrearAsync(dto, ObtenerUsuarioId());
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
        }

        // PUT api/Gastos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] GastoRequestDto dto)
        {
            await _gastoService.ActualizarAsync(id, dto, ObtenerUsuarioId());
            return NoContent();
        }

        // DELETE api/Gastos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _gastoService.EliminarAsync(id, ObtenerUsuarioId());
            return NoContent();
        }
    }
}
