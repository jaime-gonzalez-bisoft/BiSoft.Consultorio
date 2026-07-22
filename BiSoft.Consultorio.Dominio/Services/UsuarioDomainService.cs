
using BiSoft.Consultorio.Dominio.Entidades;
using BiSoft.Consultorio.Dominio.Repositories;
using BiSoft.Consultorio.Dominio.Security;
using BiSoft.Consultorio.Dominio.Validators.Reglas;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BiSoft.Consultorio.Dominio.Services
{
    public class UsuarioDomainService
    {
        private readonly ILogger<UsuarioDomainService> _logger;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly PasswordService _passwordService;

        public UsuarioDomainService(ILogger<UsuarioDomainService> logger, IUsuarioRepository usuarioRepository, PasswordService passwordService)
        {
            _logger = logger;
            _usuarioRepository = usuarioRepository;
            _passwordService = passwordService;
        }
        public async Task<Usuario> RegistrarUsuario(string nombre, string username, string password)
        {
            password.ValidatePassword(nameof(password));
            if (await _usuarioRepository.ExisteUsername(username))
            {
                throw new InvalidOperationException(
                    $"El usuario '{username}' ya está registrado.");
            }
            var passwordHash = _passwordService.Hash(password);
            var usuario = new Usuario(nombre, username, passwordHash);
            await _usuarioRepository.RegistrarUsuario(usuario);
            await _usuarioRepository.GuardarCambios();
            return usuario;
        }
        public async Task<Usuario> ActualizarNombre(Guid usuarioId, string nombre)
        {
            var usuario = await ObtenerUsuario(usuarioId);
            usuario.ActualizarNombre(nombre);
            await _usuarioRepository.GuardarCambios();
            _logger.LogInformation("Nombre actualizado para usuario: {Username}", usuario.Username);
            return usuario;
        }
        public async Task<Usuario> ActualizarUsername(Guid usuarioId, string username)
        {
            var usuario = await ObtenerUsuario(usuarioId);
            if (!string.Equals(usuario.Username, username, StringComparison.OrdinalIgnoreCase)
                && await _usuarioRepository.ExisteUsername(username))
            {
                throw new InvalidOperationException(
                    $"El usuario '{username}' ya existe.");
            }
            usuario.ActualizarUsername(username);
            await _usuarioRepository.GuardarCambios();
            _logger.LogInformation("Username actualizado: {Username}", usuario.Username);
            return usuario;
        }
        public async Task<Usuario> ActualizarPassword(Guid usuarioId, string password)
        {
            var usuario = await ObtenerUsuario(usuarioId);
            var passwordHash = _passwordService.Hash(password);
            usuario.ActualizarPassword(passwordHash);
            await _usuarioRepository.GuardarCambios();
            _logger.LogInformation("Contraseña actualizada para usuario: {Username}", usuario.Username);
            return usuario;
        }
        public async Task<Usuario> ObtenerUsuario(Guid usuarioId)
        {
            var usuario = await _usuarioRepository.ObtenerUsuario(usuarioId) ?? throw new KeyNotFoundException($"No se encontro el usuario con id {usuarioId}");
            _logger.LogInformation("Usuario obtenido: {UsuarioNombre}", usuario.Nombre);
            return usuario;
        }
        public IQueryable<Usuario> ConsultarUsuario()
        {
            var usuarios = _usuarioRepository.ConsultarUsuario();
            _logger.LogInformation("Consulta de usuarios realizada.");
            return usuarios;
        }
        public async Task<Usuario> EliminarUsuario(Guid usuarioId)
        {
            var usuario = await ObtenerUsuario(usuarioId);
            usuario.ActualizarStatus(false);
            await _usuarioRepository.GuardarCambios();
            _logger.LogInformation("Usuario eliminado: {UsuarioNombre}", usuario.Nombre);
            return usuario;
        }
    }
}
