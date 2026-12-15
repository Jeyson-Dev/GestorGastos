using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Importacion
{
    public class ImportacionResultadoDto
    {
        public int TotalFilas { get; set; }
        public int FilasExitosas { get; set; }
        public int FilasConError { get; set; }
        public List<FilaImportacionDto> Detalle { get; set; } = new(); // incluye tanto válidas como con error
    }
}
