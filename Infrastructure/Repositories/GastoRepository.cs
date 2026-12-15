using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class GastoRepository : IGastoRepository
    {
        private readonly GestorGastosDbContext _context;

        public GastoRepository(GestorGastosDbContext context)
        {
            _context = context;
        }

        public async Task<Gasto?> ObtenerPorIdAsync(int id)
            => await _context.Gastos
                .Include(g => g.Categoria)   // trae la categoría relacionada en la misma consulta
                .Include(g => g.MetodoPago)  // evita hacer otra consulta después (N+1)
                .FirstOrDefaultAsync(g => g.Id == id);

        public async Task<IEnumerable<Gasto>> ObtenerPorUsuarioAsync(int usuarioId)
            => await _context.Gastos
                .Include(g => g.Categoria)
                .Include(g => g.MetodoPago)
                .Where(g => g.UsuarioId == usuarioId)
                .OrderByDescending(g => g.Fecha)
                .ToListAsync();

        public async Task<IEnumerable<Gasto>> ObtenerPorUsuarioYMesAsync(int usuarioId, int mes, int anio)
            => await _context.Gastos
                .Include(g => g.Categoria)
                .Include(g => g.MetodoPago)
                .Where(g => g.UsuarioId == usuarioId && g.Fecha.Month == mes && g.Fecha.Year == anio)
                .ToListAsync();

        public async Task<IEnumerable<Gasto>> ObtenerPorCategoriaAsync(int categoriaId, int mes, int anio)
            => await _context.Gastos
                .Where(g => g.CategoriaId == categoriaId && g.Fecha.Month == mes && g.Fecha.Year == anio)
                .ToListAsync();

        public async Task AgregarAsync(Gasto gasto)
            => await _context.Gastos.AddAsync(gasto);

        public async Task AgregarRangoAsync(IEnumerable<Gasto> gastos)
            => await _context.Gastos.AddRangeAsync(gastos); // inserción masiva para CU07

        public void Eliminar(Gasto gasto)
            => _context.Gastos.Remove(gasto);

        public async Task GuardarCambiosAsync()
            => await _context.SaveChangesAsync();

        public async Task<IEnumerable<Gasto>> ObtenerFiltradosAsync(int usuarioId, int? categoriaId, DateTime? desde, DateTime? hasta)
        {
            var query = _context.Gastos
                .Include(g => g.Categoria)
                .Include(g => g.MetodoPago)
                .Where(g => g.UsuarioId == usuarioId);

            if (categoriaId.HasValue) query = query.Where(g => g.CategoriaId == categoriaId.Value);
            if (desde.HasValue) query = query.Where(g => g.Fecha >= desde.Value);
            if (hasta.HasValue) query = query.Where(g => g.Fecha <= hasta.Value);

            return await query.OrderByDescending(g => g.Fecha).ToListAsync();
        }
    }
}
