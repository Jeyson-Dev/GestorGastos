using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Importacion;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    
    public class ImportacionService : IImportacionService
    {
        private readonly IExcelLector _excelLector;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IMetodoPagoRepository _metodoPagoRepository;
        private readonly IGastoRepository _gastoRepository;

        public ImportacionService(
            IExcelLector excelLector,
            ICategoriaRepository categoriaRepository,
            IMetodoPagoRepository metodoPagoRepository,
            IGastoRepository gastoRepository)
        {
            _excelLector = excelLector;
            _categoriaRepository = categoriaRepository;
            _metodoPagoRepository = metodoPagoRepository;
            _gastoRepository = gastoRepository;
        }

        public async Task<ImportacionResultadoDto> ImportarAsync(Stream archivoExcel, int usuarioId)
        {
            var filas = _excelLector.LeerFilas(archivoExcel);

            // Cargamos las categorías y métodos de pago del usuario UNA sola vez
            // (evita golpear la base de datos fila por fila dentro del ciclo)
            var categorias = (await _categoriaRepository.ObtenerPorUsuarioAsync(usuarioId))
                .ToDictionary(c => c.Nombre.ToLower(), c => c);
            var metodosPago = (await _metodoPagoRepository.ObtenerPorUsuarioAsync(usuarioId))
                .ToDictionary(m => m.Nombre.ToLower(), m => m);

            var gastosParaInsertar = new List<Gasto>();

            foreach (var fila in filas)
            {
                if (!fila.EsValida) continue; // ya venía mal desde la lectura del Excel (fecha/monto)

                // Validación de negocio: la categoría y método de pago deben existir para ESTE usuario
                if (!categorias.TryGetValue(fila.CategoriaNombre.ToLower(), out var categoria))
                {
                    fila.EsValida = false;
                    fila.Error = $"La categoría '{fila.CategoriaNombre}' no existe";
                    continue;
                }

                if (!metodosPago.TryGetValue(fila.MetodoPagoNombre.ToLower(), out var metodoPago))
                {
                    fila.EsValida = false;
                    fila.Error = $"El método de pago '{fila.MetodoPagoNombre}' no existe";
                    continue;
                }

                try
                {
                    // El constructor de Gasto valida monto positivo y fecha no futura (regla en Domain)
                    var gasto = new Gasto(fila.Monto, fila.Fecha, categoria.Id, metodoPago.Id, usuarioId, fila.Descripcion);
                    gastosParaInsertar.Add(gasto);
                }
                catch (ArgumentException ex)
                {
                    fila.EsValida = false;
                    fila.Error = ex.Message;
                }
            }

            if (gastosParaInsertar.Count > 0)
            {
                await _gastoRepository.AgregarRangoAsync(gastosParaInsertar);
                await _gastoRepository.GuardarCambiosAsync();
            }

            return new ImportacionResultadoDto
            {
                TotalFilas = filas.Count,
                FilasExitosas = filas.Count(f => f.EsValida),
                FilasConError = filas.Count(f => !f.EsValida),
                Detalle = filas
            };
        }
    }
}
