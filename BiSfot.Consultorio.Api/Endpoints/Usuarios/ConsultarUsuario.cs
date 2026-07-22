using BiSoft.Consultorio.Aplicacion.DTOs.Usuario;
using BiSoft.Consultorio.Aplicacion.Services;
using Microsoft.AspNetCore.Mvc;

namespace BiSfot.Consultorio.Api.Endpoints.Usuarios
{
    public static class ConsultarUsuario
    {
        private const string ENDPOINT_NAME = "Consultar Usuario";
        public static RouteGroupBuilder MapConsultarUsuario(this RouteGroupBuilder group)
        {
            group.MapGet("{usuarioId}", async ([FromRoute] Guid usuarioId, [FromServices] UsuarioService usuarioService, CancellationToken ct) =>
            {
                var usuario = await usuarioService.ConsultarUsuario(usuarioId);
                return Results.Ok(usuario);
            })
            .Produces<ConsultarUsuarioResponse>(StatusCodes.Status200OK)
            .WithDescription("Consulta la informacion de un usuario por su ID")
            .WithSummary(ENDPOINT_NAME)
            .WithName(ENDPOINT_NAME);
            return group;
        }
    }
}
