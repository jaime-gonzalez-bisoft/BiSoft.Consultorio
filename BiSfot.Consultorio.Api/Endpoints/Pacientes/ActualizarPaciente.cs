using BiSfot.Consultorio.Api.DTOs.Paciente;
using BiSoft.Consultorio.Aplicacion.DTOs.Paciente;
using BiSoft.Consultorio.Aplicacion.Services;
using Microsoft.AspNetCore.Mvc;

namespace BiSfot.Consultorio.Api.Endpoints.Pacientes
{
    public static class ActualizarPaciente
    {
        public static RouteGroupBuilder MapActualizarPaciente(this RouteGroupBuilder group)
        {
            group.MapPut("{pacienteId}", async ([FromRoute] Guid pacienteId, [FromBody] ActualizarPacienteRequest request, PacienteService pacienteService, CancellationToken ct) =>
            {
                var paciente = await pacienteService.ActualizarPaciente(pacienteId, request.Nombre);
                return Results.Ok(paciente);
            })
            .Produces<ActualizarPacienteResponse>(StatusCodes.Status200OK)
            .WithDescription("Actualiza la información de un paciente por su ID")
            .WithSummary("Actualizar Paciente")
            .WithName("Actualizar Paciente");
            return group;
        }
    }
}
