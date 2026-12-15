using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class MetodoPagoRepository : IMetodoPagoRepository
    {
        private readonly GestorGastosDbContext _context;

        public MetodoPagoRepository(GestorGastosDbContext context)
        {
            _context = context;
        }

        public async Task<MetodoPago?> ObtenerPorIdAsync(int id)
            => await _context.MetodosPago.FirstOrDefaultAsync(m => m.Id == id);

        public async Task<IEnumerable<MetodoPago>> ObtenerPorUsuarioAsync(int usuarioId)
            => await _context.MetodosPago.Where(m => m.UsuarioId == usuarioId).ToListAsync();

        public async Task<bool> ExisteNombreDuplicadoAsync(string nombre, int usuarioId, int? idExcluir = null)
            => await _context.MetodosPago.AnyAsync(m =>
                m.UsuarioId == usuarioId &&
                m.Nombre.ToLower() == nombre.ToLower() &&
                (idExcluir == null || m.Id != idExcluir));

        public async Task<bool> TieneGastosAsociadosAsync(int metodoPagoId)
            => await _context.Gastos.AnyAsync(g => g.MetodoPagoId == metodoPagoId);

        public async Task AgregarAsync(MetodoPago metodoPago)
            => await _context.MetodosPago.AddAsync(metodoPago);

        public void Eliminar(MetodoPago metodoPago)
            => _context.MetodosPago.Remove(metodoPago);

        public async Task GuardarCambiosAsync()
            => await _context.SaveChangesAsync();
    }
}
