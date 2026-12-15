using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Exceptions
{
    // Se lanza cuando los datos de entrada no cumplen alguna regla (ej. monto negativo)
    public class ValidationException : Exception
    {
        public ValidationException(string mensaje) : base(mensaje) { }
    }
}
