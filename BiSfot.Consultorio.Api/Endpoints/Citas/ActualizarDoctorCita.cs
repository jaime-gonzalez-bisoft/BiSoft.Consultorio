using BiSfot.Consultorio.Api.DTOs.Cita;
using BiSoft.Consultorio.Aplicacion.DTOs.Cita;
using BiSoft.Consultorio.Aplicacion.Services;
using Microsoft.AspNetCore.Mvc;

namespace BiSfot.Consultorio.Api.Endpoints.Citas
{
    public static class ActualizarDoctorCita
    {
        private const string ENDPOINT_NAME = "Actualizar Doctor Cita";
        public static RouteGroupBuilder MapActualizarDoctorCita(this RouteGroupBuilder group)
        {
            group.MapPut("{citaId}/doctor", async ([FromRoute] Guid citaId, [FromBody] ActualizarDoctorCitaRequest request, CitaService citaService, CancellationToken ct) =>
            {
                var cita = await citaService.ActualizarDoctorCita(citaId, request.DoctorId);
                return Results.Ok(cita);
            })
            .Produces<ActualizarDoctorCitaResponse>(StatusCodes.Status200OK)
            .WithDescription("Actualiza el doctor de una cita por su ID")
            .WithSummary(ENDPOINT_NAME)
            .WithName(ENDPOINT_NAME);
            return group;
        }
    }
}
