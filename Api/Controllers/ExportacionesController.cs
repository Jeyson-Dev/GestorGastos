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
    public class ExportacionesController : ControllerBase
    {
        private readonly IExportacionService _exportacionService;

        public ExportacionesController(IExportacionService exportacionService)
        {
            _exportacionService = exportacionService;
        }

        private int ObtenerUsuarioId()
            => int.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        [HttpGet("excel")]
        public async Task<IActionResult> ExportarExcel()
        {
            var bytes = await _exportacionService.ExportarExcelAsync(ObtenerUsuarioId());
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "gastos.xlsx");
        }

        [HttpGet("txt")]
        public async Task<IActionResult> ExportarTxt()
        {
            var bytes = await _exportacionService.ExportarTxtAsync(ObtenerUsuarioId());
            return File(bytes, "text/plain", "gastos.txt");
        }

        [HttpGet("json")]
        public async Task<IActionResult> ExportarJson()
        {
            var bytes = await _exportacionService.ExportarJsonAsync(ObtenerUsuarioId());
            return File(bytes, "application/json", "gastos.json");
        }
    }
}
