using Microsoft.AspNetCore.Mvc;
using Application.DTOs.Categoria;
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
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        private int ObtenerUsuarioId()
            => int.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        // GET api/Categorias
        [HttpGet]
        public async Task<IActionResult> ObtenerTodas()
        {
            var categorias = await _categoriaService.ObtenerPorUsuarioAsync(ObtenerUsuarioId());
            return Ok(categorias);
        }

        // POST api/Categorias
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CategoriaRequestDto dto)
        {
            var creada = await _categoriaService.CrearAsync(dto, ObtenerUsuarioId());
            return Ok(creada);
        }

        // PUT api/Categorias/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] CategoriaRequestDto dto)
        {
            await _categoriaService.ActualizarAsync(id, dto, ObtenerUsuarioId());
            return NoContent();
        }

        // DELETE api/Categorias/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id, [FromQuery] int? categoriaDestinoId)
        {
            await _categoriaService.EliminarConReasignacionAsync(id, categoriaDestinoId, ObtenerUsuarioId());
            return NoContent();
        }
    }
}
