using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.Presupuesto
{
    public class PresupuestoRequestDto
    {
        [Required(ErrorMessage = "El mes es obligatorio")]
        [Range(1, 12, ErrorMessage = "El mes debe estar entre 1 y 12")]
        public int Mes { get; set; }

        [Required(ErrorMessage = "El año es obligatorio")]
        [Range(2000, 2100, ErrorMessage = "El año no es válido")]
        public int Anio { get; set; }

        [Required(ErrorMessage = "El monto límite es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El monto límite debe ser mayor a 0")]
        public decimal MontoLimite { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una categoría")]
        public int CategoriaId { get; set; }
    }
}
