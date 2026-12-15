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

        public async Task CambiarPasswordAsync(int usuarioId, CambiarPasswordDto dto)
        {
            var usuario = await _usuarioRepository.ObtenerPorIdAsync(usuarioId)
                ?? throw new NotFoundException("Usuario no encontrado");

            // Verifica que el usuario realmente conozca su password actual antes de cambiarla
            if (!_passwordHasher.Verificar(dto.PasswordActual, usuario.PasswordHash))
                throw new ValidationException("La contraseña actual es incorrecta");

            var nuevoHash = _passwordHasher.Hashear(dto.PasswordNueva);
            usuario.CambiarPassword(nuevoHash);

            await _usuarioRepository.GuardarCambiosAsync();
        }
    }
}
