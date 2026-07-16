using BiSfot.Consultorio.Api.DTOs.Paciente;
using BiSoft.Consultorio.Aplicacion.DTOs.Paciente;
using BiSoft.Consultorio.Aplicacion.Services;
using Microsoft.AspNetCore.Mvc;

namespace BiSfot.Consultorio.Api.Endpoints.Pacientes
{
    public static class RegistrarPaciente
    {
        private const string ENDPOINT_NAME = "Registrar Paciente";
        public static RouteGroupBuilder MapRegistrarPaciente(this RouteGroupBuilder group)
        {
            group.MapPost("", async ([FromBody] RegistrarPacienteRequest request, PacienteService pacienteService, CancellationToken ct) =>
            {
                var paciente = await pacienteService.RegistrarPaciente(request.Nombre);
                return Results.Created($"{paciente.Id}", paciente);
            })
            .Produces<RegistrarPacienteResponse>(StatusCodes.Status201Created)
            .WithDescription("Registra un nuevo paciente en el sistema.")
            .WithSummary(ENDPOINT_NAME)
            .WithName(ENDPOINT_NAME);
            return group;
        }
    }
}
