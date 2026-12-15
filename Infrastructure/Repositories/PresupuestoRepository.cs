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
    }
}
