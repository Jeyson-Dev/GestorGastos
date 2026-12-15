using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs.Usuario
{
    public class CambiarPasswordDto
    {
        [Required(ErrorMessage = "La contraseña actual es obligatoria")]
        public string PasswordActual { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña nueva es obligatoria")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña nueva debe tener al menos 6 caracteres")]
        public string PasswordNueva { get; set; } = string.Empty;
    }
}
