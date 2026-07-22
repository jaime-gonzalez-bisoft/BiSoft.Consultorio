using BiSoft.Consultorio.Aplicacion.DTOs.Usuario;
using BiSoft.Consultorio.Dominio.Services;
using Mapster;
using Microsoft.Extensions.Logging;

namespace BiSoft.Consultorio.Aplicacion.Services
{
    public class UsuarioService
    {
        private readonly ILogger<UsuarioService> _logger;
        private readonly UsuarioDomainService _usuarioDomainService;
        public UsuarioService(ILogger<UsuarioService> logger, UsuarioDomainService usuarioDomainService)
        {
            _logger = logger;
            _usuarioDomainService = usuarioDomainService;
        }
        public async Task<RegistrarUsuarioResponse> RegistrarUsuario(string nombre, string username, string password)
        {
            var usuario = await _usuarioDomainService.RegistrarUsuario(nombre, username, password);
            _logger.LogInformation("Usuario registrada: {UsuarioNombre}", usuario.Nombre);
            return usuario.Adapt<RegistrarUsuarioResponse>();
        }
        public async Task<ConsultarUsuarioResponse> ConsultarUsuario(Guid usuarioId)
        {
            var usuario = await _usuarioDomainService.ObtenerUsuario(usuarioId);
            _logger.LogInformation("Usuario obtenida con id: {usuarioId}", usuarioId);
            return usuario.Adapt<ConsultarUsuarioResponse>();
        }
        public async Task<ActualizarNombreUsuarioResponse> ActualizarNombre(Guid usuarioId, string nombre)
        {
            var usuario = await _usuarioDomainService.ActualizarNombre(usuarioId, nombre);
            _logger.LogInformation("Nombre de usuario actualizado con id: {usuarioId}", usuarioId);
            return usuario.Adapt<ActualizarNombreUsuarioResponse>();
        }
        public async Task<ActualizarNombreUsuarioResponse> ActualizarUsername(Guid usuarioId, string username)
        {
            var usuario = await _usuarioDomainService.ActualizarUsername(usuarioId, username);
            _logger.LogInformation("Username actualizado con id: {usuarioId}", usuarioId);
            return usuario.Adapt<ActualizarNombreUsuarioResponse>();
        }
        public async Task<ActualizarNombreUsuarioResponse> ActualizarPassword(Guid usuarioId, string password)
        {
            var usuario = await _usuarioDomainService.ActualizarPassword(usuarioId, password);
            _logger.LogInformation("Password actualizado con id: {usuarioId}", usuarioId);
            return usuario.Adapt<ActualizarNombreUsuarioResponse>();
        }
        public async Task<EliminarUsuarioResponse> EliminarUsuario(Guid usuarioId)
        {
            var usuario = await _usuarioDomainService.EliminarUsuario(usuarioId);
            _logger.LogInformation("Usuario eliminada con id: {usuarioId}", usuarioId);
            return usuario.Adapt<EliminarUsuarioResponse>();
        }
    }
}
