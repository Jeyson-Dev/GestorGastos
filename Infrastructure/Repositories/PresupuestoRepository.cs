using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class PresupuestoRepository : IPresupuestoRepository
    {
        private readonly GestorGastosDbContext _context;

        public PresupuestoRepository(GestorGastosDbContext context)
        {
            _context = context;
        }

        public async Task<Presupuesto?> ObtenerPorIdAsync(int id)
            => await _context.Presupuestos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<IEnumerable<Presupuesto>> ObtenerPorUsuarioAsync(int usuarioId)
            => await _context.Presupuestos
                .Include(p => p.Categoria)
                .Where(p => p.UsuarioId == usuarioId)
                .ToListAsync();

        public async Task<Presupuesto?> ObtenerPorCategoriaYMesAsync(int categoriaId, int mes, int anio, int usuarioId)
            => await _context.Presupuestos
                .FirstOrDefaultAsync(p =>
                    p.CategoriaId == categoriaId &&
                    p.Mes == mes &&
                    p.Anio == anio &&
                    p.UsuarioId == usuarioId);

        public async Task AgregarAsync(Presupuesto presupuesto)
            => await _context.Presupuestos.AddAsync(presupuesto);

        public void Eliminar(Presupuesto presupuesto)
            => _context.Presupuestos.Remove(presupuesto);

        public async Task GuardarCambiosAsync()
            => await _context.SaveChangesAsync();
    }
}
