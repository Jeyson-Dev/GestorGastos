using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly GestorGastosDbContext _context;

        public UsuarioRepository(GestorGastosDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> ObtenerPorIdAsync(int id)
            => await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

        public async Task<Usuario?> ObtenerPorEmailAsync(string email)
            => await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

        public async Task<bool> ExisteEmailAsync(string email)
            => await _context.Usuarios.AnyAsync(u => u.Email == email);

        public async Task AgregarAsync(Usuario usuario)
            => await _context.Usuarios.AddAsync(usuario);

        public async Task GuardarCambiosAsync()
            => await _context.SaveChangesAsync();
    }
}
