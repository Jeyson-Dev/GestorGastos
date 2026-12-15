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
    }
}
