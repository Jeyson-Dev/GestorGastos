using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.MetodoPago
{
    using System.ComponentModel.DataAnnotations;

    public class MetodoPagoRequestDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "El ícono no puede superar los 50 caracteres")]
        public string? Icono { get; set; }
    }
}
