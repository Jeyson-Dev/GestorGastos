using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Usuario;
using Application.Exceptions;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;

namespace Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPasswordHasher _passwordHasher;

        public UsuarioService(IUsuarioRepository usuarioRepository, IPasswordHasher passwordHasher)
        {
            _usuarioRepository = usuarioRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task ActualizarPerfilAsync(int usuarioId, ActualizarPerfilDto dto)
        {
            var usuario = await _usuarioRepository.ObtenerPorIdAsync(usuarioId)
                ?? throw new NotFoundException("Usuario no encontrado");

            usuario.CambiarNombre(dto.Nombre); // la validación del nombre vive en la entidad
            await _usuarioRepository.GuardarCambiosAsync();
        }
    }
}
