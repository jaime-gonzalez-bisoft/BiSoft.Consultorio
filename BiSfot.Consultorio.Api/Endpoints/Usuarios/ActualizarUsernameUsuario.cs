using BiSfot.Consultorio.Api.DTOs.Security;
using BiSoft.Consultorio.Aplicacion.DTOs.Usuario;
using BiSoft.Consultorio.Aplicacion.Services;
using Microsoft.AspNetCore.Mvc;

namespace BiSfot.Consultorio.Api.Endpoints.Usuarios
{
    public static class ActualizarUsername
    {
        private const string ENDPOINT_NAME = "Actualizar Username Usuario";

        public static RouteGroupBuilder MapActualizarUsername(this RouteGroupBuilder group)
        {
            group.MapPut("{usuarioId}/username", async ([FromRoute] Guid usuarioId, [FromBody] ActualizarUsernameRequest request, [FromServices] UsuarioService usuarioService, CancellationToken ct) =>
            {
                var usuario = await usuarioService.ActualizarUsername(usuarioId, request.Username);
                return Results.Ok(usuario);
            })
            .Produces<ActualizarUsernameUsuarioResponse>(StatusCodes.Status200OK)
            .WithDescription("Actualiza el username de un usuario existente.")
            .WithSummary(ENDPOINT_NAME)
            .WithName(ENDPOINT_NAME);
            return group;
        }
    }
}
