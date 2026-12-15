using Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Security
{
    public class PasswordHasher : IPasswordHasher
    {
        // Convierte la contraseña plana en un hash irreversible con "sal" incluida automáticamente
        public string Hashear(string passwordPlano)
            => BCrypt.Net.BCrypt.HashPassword(passwordPlano);
    }
}
