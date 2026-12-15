using Microsoft.AspNetCore.Mvc;
using Application.DTOs.Auth;
using Application.Interfaces.Services;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // esto genera la ruta base: api/Auth
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
    }
}
