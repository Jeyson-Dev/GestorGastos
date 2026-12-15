using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Reportes
{
    public class DesgloseCategoriaDto
    {
        public string CategoriaNombre { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public decimal Porcentaje { get; set; } // % del total del mes que representa esta categoría
    }
}
