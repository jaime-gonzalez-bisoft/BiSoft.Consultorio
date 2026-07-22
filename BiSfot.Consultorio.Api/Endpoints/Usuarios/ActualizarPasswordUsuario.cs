using BiSfot.Consultorio.Api.DTOs.Security;
using BiSoft.Consultorio.Aplicacion.DTOs.Usuario;
using BiSoft.Consultorio.Aplicacion.Services;
using Microsoft.AspNetCore.Mvc;

namespace BiSfot.Consultorio.Api.Endpoints.Usuarios
{
    public static class ActualizarPassword
    {
        private const string ENDPOINT_NAME = "Actualizar Password Usuario";

        public static RouteGroupBuilder MapActualizarPassword(this RouteGroupBuilder group)
        {
            group.MapPut("{usuarioId}/password", async ([FromRoute] Guid usuarioId, [FromBody] ActualizarPasswordRequest request, [FromServices] UsuarioService usuarioService, CancellationToken ct) =>
            {
                var usuario = await usuarioService.ActualizarPassword(usuarioId, request.Password);
                return Results.Ok(usuario);
            })
            .Produces<ActualizarPasswordUsuarioResponse>(StatusCodes.Status200OK)
            .WithDescription("Actualiza la contraseña de un usuario existente.")
            .WithSummary(ENDPOINT_NAME)
            .WithName(ENDPOINT_NAME);
            return group;
        }
    }
}
