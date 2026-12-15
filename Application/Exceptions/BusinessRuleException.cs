using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Exceptions
{
    // Se lanza cuando se rompe una regla de negocio (ej. eliminar categoría con gastos asociados)
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string mensaje) : base(mensaje) { }
    }
}
