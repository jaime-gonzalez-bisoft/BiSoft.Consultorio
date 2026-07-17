using BiSfot.Consultorio.Api.DTOs.Cita;
using BiSoft.Consultorio.Aplicacion.DTOs.Cita;
using BiSoft.Consultorio.Aplicacion.Services;
using Microsoft.AspNetCore.Mvc;

namespace BiSfot.Consultorio.Api.Endpoints.Citas
{
    public static class ActualizarDiagnosticoCita
    {
        private const string ENDPOINT_NAME = "Actualizar Diagnostico Cita";
        public static RouteGroupBuilder MapActualizarDiagnosticoCita(this RouteGroupBuilder group)
        {
            group.MapPut("{citaId}/diagnostico", async ([FromRoute] Guid citaId, [FromBody] ActualizarDiagnosticoCitaRequest request, CitaService citaService, CancellationToken ct) =>
            {
                var cita = await citaService.ActualizarDiagnosticoCita(citaId, request.Diagnostico);
                return Results.Ok(cita);
            })
            .Produces<ActualizarDiagnosticoCitaResponse>(StatusCodes.Status200OK)
            .WithDescription("Actualiza el diagnostico de una cita por su ID")
            .WithSummary(ENDPOINT_NAME)
            .WithName(ENDPOINT_NAME);
            return group;
        }
    }
}
