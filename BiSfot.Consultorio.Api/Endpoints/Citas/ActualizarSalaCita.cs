using BiSfot.Consultorio.Api.DTOs.Cita;
using BiSoft.Consultorio.Aplicacion.DTOs.Cita;
using BiSoft.Consultorio.Aplicacion.Services;
using Microsoft.AspNetCore.Mvc;

namespace BiSfot.Consultorio.Api.Endpoints.Citas
{
    public static class ActualizarSalaCita
    {
        private const string ENDPOINT_NAME = "Actualizar Sala Cita";
        public static RouteGroupBuilder MapActualizarSalaCita(this RouteGroupBuilder group)
        {
            group.MapPut("{citaId}/sala", async ([FromRoute] Guid citaId, [FromBody] ActualizarSalaCitaRequest request, CitaService citaService, CancellationToken ct) =>
            {
                var cita = await citaService.ActualizarSalaCita(citaId, request.SalaId);
                return Results.Ok(cita);
            })
            .Produces<ActualizarSalaCitaResponse>(StatusCodes.Status200OK)
            .WithDescription("Actualiza la sala de una cita por su ID")
            .WithSummary(ENDPOINT_NAME)
            .WithName(ENDPOINT_NAME);
            return group;
        }
    }
}
