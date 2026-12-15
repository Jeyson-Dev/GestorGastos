using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Exceptions
{
    // Se lanza cuando buscas algo por Id y no existe (ej. GET /gastos/999)
    public class NotFoundException : Exception
    {
        public NotFoundException(string mensaje) : base(mensaje) { }
    }
}
