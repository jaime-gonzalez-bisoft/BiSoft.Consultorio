using BiSoft.Consultorio.Aplicacion.DTOs.Doctor;
using BiSoft.Consultorio.Aplicacion.Services;
using Microsoft.AspNetCore.Mvc;

namespace BiSfot.Consultorio.Api.Endpoints.Doctores
{
    public static class ConsultarDoctor
    {
        private const string ENDPOINT_NAME = "Consultar Doctor";
        public static RouteGroupBuilder MapConsultarDoctor(this RouteGroupBuilder group)
        {
            group.MapGet("{doctorId}", async ([FromRoute] Guid doctorId, DoctorService doctorService, CancellationToken ct) =>
            {
                var doctor = await doctorService.ConsultarDoctor(doctorId);
                return Results.Ok(doctor);
            })
            .Produces<ConsultarDoctorResponse>(StatusCodes.Status200OK)
            .WithDescription("Consulta la informacion de un doctor por su ID")
            .WithSummary(ENDPOINT_NAME)
            .WithName(ENDPOINT_NAME);
            return group;
        }
    }
}
