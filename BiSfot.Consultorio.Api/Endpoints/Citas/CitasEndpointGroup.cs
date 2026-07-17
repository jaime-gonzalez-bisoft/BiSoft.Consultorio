namespace BiSfot.Consultorio.Api.Endpoints.Citas
{
    public static class CitasEndpointGroup
    {
        public static RouteGroupBuilder MapCitasEndpoints(this RouteGroupBuilder group)
        {
            var citasGroup = group.MapGroup("citas").WithTags("Citas");
            citasGroup.MapEndpoints();
            return citasGroup;
        }
        private static RouteGroupBuilder MapEndpoints(this RouteGroupBuilder group)
        {
            group.MapConsultarCita()
                 .MapRegistrarCita()
                 .MapActualizarFechaCita()
                 .MapActualizarDoctorCita()
                 .MapActualizarDiagnosticoCita()
                 .MapActualizarSalaCita()
                 .MapEliminarCita();
            return group;
        }
    }
}
