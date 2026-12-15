using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    // Formato estándar en el que la API devuelve CUALQUIER error al frontend
    public class ErrorResponseDto
    {
        public string Mensaje { get; set; } = string.Empty;
        public string? Detalle { get; set; }
    }
}
