using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly GestorGastosDbContext _context;

        public CategoriaRepository(GestorGastosDbContext context)
        {
            _context = context;
        }

        public async Task<Categoria?> ObtenerPorIdAsync(int id)
            => await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id);

        public async Task<IEnumerable<Categoria>> ObtenerPorUsuarioAsync(int usuarioId)
            => await _context.Categorias.Where(c => c.UsuarioId == usuarioId).ToListAsync();

        public async Task<bool> ExisteNombreDuplicadoAsync(string nombre, int usuarioId, int? idExcluir = null)
            => await _context.Categorias.AnyAsync(c =>
                c.UsuarioId == usuarioId &&
                c.Nombre.ToLower() == nombre.ToLower() &&
                (idExcluir == null || c.Id != idExcluir)); // al editar, no te compares contigo mismo

        public async Task<bool> TieneGastosAsociadosAsync(int categoriaId)
            => await _context.Gastos.AnyAsync(g => g.CategoriaId == categoriaId);

        public async Task AgregarAsync(Categoria categoria)
            => await _context.Categorias.AddAsync(categoria);

        public void Eliminar(Categoria categoria)
            => _context.Categorias.Remove(categoria);

        public async Task GuardarCambiosAsync()
            => await _context.SaveChangesAsync();
        public async Task ReasignarGastosAsync(int categoriaOrigenId, int categoriaDestinoId)
        {
            var gastos = await _context.Gastos.Where(g => g.CategoriaId == categoriaOrigenId).ToListAsync();
            foreach (var gasto in gastos)
            {
                gasto.CambiarCategoria(categoriaDestinoId); // ver método nuevo abajo
            }
        }
    }
}
