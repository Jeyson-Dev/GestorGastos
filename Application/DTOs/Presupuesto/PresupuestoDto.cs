using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Presupuesto
{
    public class PresupuestoDto
    {
        public int Id { get; set; }
        public int Mes { get; set; }
        public int Anio { get; set; }
        public decimal MontoLimite { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;

        // Estos 3 campos son calculados, no vienen de la entidad directamente (CU08)
        public decimal GastoActual { get; set; }
        public decimal PorcentajeConsumido { get; set; }
        public string NivelAlerta { get; set; } = string.Empty; // Normal, 50, 80, 100
    }
}
