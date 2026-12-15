using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.MetodoPago
{
    public class MetodoPagoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Icono { get; set; }
    }
}
