using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface ITokenService
    {
        // Genera el JWT a partir del usuario autenticado
        string GenerarToken(Usuario usuario);
    }
}
