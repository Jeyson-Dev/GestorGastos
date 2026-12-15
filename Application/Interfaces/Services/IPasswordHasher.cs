using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface IPasswordHasher
    {
        string Hashear(string passwordPlano);
        bool Verificar(string passwordPlano, string passwordHash);
    }
}
