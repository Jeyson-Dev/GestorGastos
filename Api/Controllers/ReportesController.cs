using Microsoft.AspNetCore.Mvc;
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
    public class ReportesController : ControllerBase
    {
        private readonly IReporteService _reporteService;

        public ReportesController(IReporteService reporteService)
        {
            _reporteService = reporteService;
        }

        private int ObtenerUsuarioId()
            => int.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        // GET api/Reportes/mensual?mes=8&anio=2026
        [HttpGet("mensual")]
        public async Task<IActionResult> ObtenerReporteMensual([FromQuery] int mes, [FromQuery] int anio)
        {
            var reporte = await _reporteService.ObtenerReporteMensualAsync(ObtenerUsuarioId(), mes, anio);
            return Ok(reporte);
        }
    }
}
