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
    public class ImportacionController : ControllerBase
    {
        private readonly IImportacionService _importacionService;

        public ImportacionController(IImportacionService importacionService)
        {
            _importacionService = importacionService;
        }

        private int ObtenerUsuarioId()
            => int.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        // POST api/Importacion/excel
        [HttpPost("excel")]
        public async Task<IActionResult> ImportarExcel(IFormFile archivo)
        {
            if (archivo is null || archivo.Length == 0)
                return BadRequest("Debe adjuntar un archivo Excel");

            using var stream = archivo.OpenReadStream();
            var resultado = await _importacionService.ImportarAsync(stream, ObtenerUsuarioId());

            return Ok(resultado);
        }
    }
}
