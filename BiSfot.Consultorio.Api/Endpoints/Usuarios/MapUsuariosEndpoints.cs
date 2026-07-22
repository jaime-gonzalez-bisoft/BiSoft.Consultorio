namespace BiSfot.Consultorio.Api.Endpoints.Usuarios
{
    public static class UsuariosEndpointGroup
    {
        public static RouteGroupBuilder MapUsuariosEndpoints(this RouteGroupBuilder group)
        {
            var usuarioGroup = group.MapGroup("usuarios").WithTags("Usuarios");
            usuarioGroup.MapEndpoints();
            return usuarioGroup;
        }
        private static RouteGroupBuilder MapEndpoints(this RouteGroupBuilder group)
        {
            group.MapConsultarUsuario()
                 .MapRegistrarUsuario()
                 .MapActualizarNombre()
                 .MapActualizarUsername()
                 .MapActualizarPassword()
                 .MapEliminarUsuario();
            return group;
        }
    }
}