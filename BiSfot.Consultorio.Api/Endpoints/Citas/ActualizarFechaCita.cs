using BiSfot.Consultorio.Api.DTOs.Cita;
using BiSoft.Consultorio.Aplicacion.DTOs.Cita;
using BiSoft.Consultorio.Aplicacion.Services;
using Microsoft.AspNetCore.Mvc;

namespace BiSfot.Consultorio.Api.Endpoints.Citas
{
    public static class ActualizarFechaCita
    {
        private const string ENDPOINT_NAME = "Actualizar Fecha Cita";
        public static RouteGroupBuilder MapActualizarFechaCita(this RouteGroupBuilder group)
        {
            group.MapPut("{citaId}/fecha", async ([FromRoute] Guid citaId, [FromBody] ActualizarFechaCitaRequest request, CitaService citaService, CancellationToken ct) =>
            {
                var cita = await citaService.ActualizarFechaCita(citaId, request.Fecha);
                return Results.Ok(cita);
            })
            .Produces<ActualizarFechaCitaResponse>(StatusCodes.Status200OK)
            .WithDescription("Actualiza la fecha de una cita por su ID")
            .WithSummary(ENDPOINT_NAME)
            .WithName(ENDPOINT_NAME);
            return group;
        }
    }
}
