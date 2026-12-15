using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Reportes
{
    public class ReporteMensualDto
    {
        public int Mes { get; set; }
        public int Anio { get; set; }
        public decimal TotalGastado { get; set; }
        public decimal TotalMesAnterior { get; set; }
        public decimal DiferenciaPorcentual { get; set; } // comparación mes actual vs anterior
        public List<DesgloseCategoriaDto> DesglosePorCategoria { get; set; } = new();
        public List<string> TopCategorias { get; set; } = new(); // nombres, ordenadas de mayor a menor gasto
    }
}
