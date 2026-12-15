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
    }
}
