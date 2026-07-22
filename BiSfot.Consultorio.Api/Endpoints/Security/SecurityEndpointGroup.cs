namespace BiSfot.Consultorio.Api.Endpoints.Security
{
    public static class SecurityEndpointGroup
    {
        public static RouteGroupBuilder MapSecurityEndpoints(this RouteGroupBuilder group)
        {
            var securityGroup = group.MapGroup("auth").WithTags("Seguridad");
            securityGroup.MapEndpoints();
            return securityGroup;
        }
        private static RouteGroupBuilder MapEndpoints(this RouteGroupBuilder group)
        {
            group.MapLogin();
            return group;
        }
    }
}
