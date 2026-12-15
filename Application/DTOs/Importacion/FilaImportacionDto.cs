using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Importacion
{
    public class FilaImportacionDto
    {
        public int NumeroFila { get; set; }
        public bool EsValida { get; set; }
        public string? Error { get; set; } // null si EsValida = true

        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public string? Descripcion { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
        public string MetodoPagoNombre { get; set; } = string.Empty;
    }
}
