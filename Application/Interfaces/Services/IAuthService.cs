using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Auth;

namespace Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegistrarAsync(RegistroUsuarioDto dto); // CU01
        Task<AuthResponseDto> LoginAsync(LoginDto dto); // CU02
    }
}
