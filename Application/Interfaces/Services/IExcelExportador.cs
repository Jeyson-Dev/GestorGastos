using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface IExcelExportador
    {
        byte[] Generar(IEnumerable<Gasto> gastos);
    }
}
