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
    }
}
