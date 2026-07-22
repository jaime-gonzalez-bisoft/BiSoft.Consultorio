using BiSfot.Consultorio.Api.DTOs.Security;
using BiSoft.Consultorio.Aplicacion.DTOs.Usuario;
using BiSoft.Consultorio.Aplicacion.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BiSfot.Consultorio.Api.Endpoints.Usuarios
{
    public static class RegistrarUsuario
    {
        private const string ENDPOINT_NAME = "Registrar Usuario";
        public static RouteGroupBuilder MapRegistrarUsuario(this RouteGroupBuilder group)
        {
            group.MapPost("", [AllowAnonymous] async ([FromBody] RegistrarUsuarioRequest request, [FromServices] UsuarioService usuarioService, CancellationToken ct) =>
            {
                var usuario = await usuarioService.RegistrarUsuario(request.Nombre, request.Username, request.Password);
                return Results.Created($"{usuario.Id}", usuario);
            })
            .Produces<RegistrarUsuarioResponse>(StatusCodes.Status201Created)
            .WithDescription("Registra un nuevo usuario en el sistema.")
            .WithSummary(ENDPOINT_NAME)
            .WithName(ENDPOINT_NAME);
            return group;
        }
    }
}
