using BiSfot.Consultorio.Api.Endpoints.Pacientes;

namespace BiSfot.Consultorio.Api.Endpoints.Doctores
{
    public static class PacientesEndpointGroup
    {
        public static RouteGroupBuilder MapPacientesEndpoints(this RouteGroupBuilder group)
        {
            var pacientesGroup = group.MapGroup("pacientes").WithTags("Pacientes");
            pacientesGroup.MapEndpoints();
            return pacientesGroup;
        }
        private static RouteGroupBuilder MapEndpoints(this RouteGroupBuilder group)
        {
            group.MapConsultarPaciente()
                 .MapRegistrarPaciente()
                 .MapActualizarPaciente()
                 .MapEliminarPaciente();
            return group;
        }
    }
}
