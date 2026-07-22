using BiSfot.Consultorio.Api.DTOs.Security;
using BiSoft.Consultorio.Aplicacion.DTOs.Usuario;
using BiSoft.Consultorio.Aplicacion.Services;
using Microsoft.AspNetCore.Mvc;

namespace BiSfot.Consultorio.Api.Endpoints.Usuarios
{
    public static class ActualizarNombreUsuario
    {
        private const string ENDPOINT_NAME = "Actualizar Nombre Usuario";

        public static RouteGroupBuilder MapActualizarNombre(this RouteGroupBuilder group)
        {
            group.MapPut("{usuarioId}/nombre", async ([FromRoute] Guid usuarioId, [FromBody] ActualizarNombreRequest request, [FromServices] UsuarioService usuarioService, CancellationToken ct) =>
            {
                var usuario = await usuarioService.ActualizarNombre(usuarioId, request.Nombre);
                return Results.Ok(usuario);
            })
            .Produces<ActualizarNombreUsuarioResponse>(StatusCodes.Status200OK)
            .WithDescription("Actualiza el nombre de un usuario existente.")
            .WithSummary(ENDPOINT_NAME)
            .WithName(ENDPOINT_NAME);
            return group;
        }
    }
}
