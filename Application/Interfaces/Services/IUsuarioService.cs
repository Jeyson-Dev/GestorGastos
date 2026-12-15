using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Usuario;

namespace Application.Interfaces.Services
{
    public interface IUsuarioService
    {
        Task ActualizarPerfilAsync(int usuarioId, ActualizarPerfilDto dto); // CU03
        Task CambiarPasswordAsync(int usuarioId, CambiarPasswordDto dto); // CU03
    }
}
