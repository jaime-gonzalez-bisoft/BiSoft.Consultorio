using BiSfot.Consultorio.Api.DTOs.Cita;
using BiSoft.Consultorio.Aplicacion.DTOs.Cita;
using BiSoft.Consultorio.Aplicacion.Services;
using Microsoft.AspNetCore.Mvc;

namespace BiSfot.Consultorio.Api.Endpoints.Citas
{
    public static class RegistrarCita
    {
        private const string ENDPOINT_NAME = "Registrar Cita";
        public static RouteGroupBuilder MapRegistrarCita(this RouteGroupBuilder group)
        {
            group.MapPost("", async ([FromBody] RegistrarCitaRequest request, CitaService citaService, CancellationToken ct) =>
            {
                var cita = await citaService.RegistrarCita(request.PacienteId, request.DoctorId, request.SalaId, request.Fecha, request.Motivo, request.Diagnostico);
                return Results.Created($"{cita.Id}", cita);
            })
            .Produces<RegistrarCitaResponse>(StatusCodes.Status201Created)
            .WithDescription("Registra una nueva cita en el sistema.")
            .WithSummary(ENDPOINT_NAME)
            .WithName(ENDPOINT_NAME);
            return group;
        }
    }
}
