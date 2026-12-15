using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Auth;
using Application.Exceptions;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public AuthService(IUsuarioRepository usuarioRepository, IPasswordHasher passwordHasher, ITokenService tokenService)
        {
            _usuarioRepository = usuarioRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDto> RegistrarAsync(RegistroUsuarioDto dto)
        {
            // Regla de negocio: no permitir emails duplicados (CU01)
            if (await _usuarioRepository.ExisteEmailAsync(dto.Email))
                throw new BusinessRuleException("Ya existe un usuario registrado con este email");

            var passwordHash = _passwordHasher.Hashear(dto.Password);
            var usuario = new Usuario(dto.Nombre, dto.Email, passwordHash);

            await _usuarioRepository.AgregarAsync(usuario);
            await _usuarioRepository.GuardarCambiosAsync();

            var token = _tokenService.GenerarToken(usuario);

            return new AuthResponseDto
            {
                Token = token,
                UsuarioId = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var usuario = await _usuarioRepository.ObtenerPorEmailAsync(dto.Email);

            // Mensaje genérico a propósito: no reveles si fue el email o el password lo incorrecto
            if (usuario is null || !_passwordHasher.Verificar(dto.Password, usuario.PasswordHash))
                throw new ValidationException("Email o contraseña incorrectos");

            var token = _tokenService.GenerarToken(usuario);

            return new AuthResponseDto
            {
                Token = token,
                UsuarioId = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email
            };
        }
    }
}
