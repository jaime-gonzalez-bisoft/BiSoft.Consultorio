using BiSoft.Consultorio.Aplicacion.DTOs.Usuario;
using BiSoft.Consultorio.Aplicacion.Services;
using Microsoft.AspNetCore.Mvc;

namespace BiSfot.Consultorio.Api.Endpoints.Usuarios
{
    public static class EliminarUsuario
    {
        private const string ENDPOINT_NAME = "Eliminar Usuario";
        public static RouteGroupBuilder MapEliminarUsuario(this RouteGroupBuilder group)
        {
            group.MapDelete("{usuarioId}", async ([FromRoute] Guid usuarioId, [FromServices] UsuarioService usuarioService, CancellationToken ct) =>
            {
                await usuarioService.EliminarUsuario(usuarioId);
                return Results.NoContent();
            })
            .Produces<EliminarUsuarioResponse>(StatusCodes.Status204NoContent)
            .WithDescription("Elimina un usuario existente por su ID")
            .WithSummary(ENDPOINT_NAME)
            .WithName(ENDPOINT_NAME);
            return group;
        }
    }
}
