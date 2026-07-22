using BiSfot.Consultorio.Api.Endpoints.Citas;
using BiSfot.Consultorio.Api.Endpoints.Doctores;
using BiSfot.Consultorio.Api.Endpoints.Salas;
using BiSfot.Consultorio.Api.Endpoints.Security;
using BiSfot.Consultorio.Api.Endpoints.Usuarios;
using Microsoft.OpenApi;

namespace BiSfot.Consultorio.Api.Extensions
{
    public static class WebApplicationExtensions
    {
        public static WebApplication MapEndpoints(this WebApplication app)
        {
            var apiEndpoints = app.MapGroup("api").RequireRateLimiting(Program.RATE_LIMITER_POLICY_NAME).RequireAuthorization();
            apiEndpoints.MapDoctoresEndpoints();
            apiEndpoints.MapPacientesEndpoints();
            apiEndpoints.MapSalasEndpoints();
            apiEndpoints.MapCitasEndpoints();
            apiEndpoints.MapSecurityEndpoints();
            apiEndpoints.MapUsuariosEndpoints();
            apiEndpoints.AddOpenApi();
            return app;
        }
        private static RouteGroupBuilder AddOpenApi(this RouteGroupBuilder group)
        {
            return group.AddOpenApiOperationTransformer((options, context, ct) =>
            {
                options.Responses ??= new OpenApiResponses();
                options.Responses["400"] = new OpenApiResponse { Description = "Solicitud incorrecta" };
                options.Responses["404"] = new OpenApiResponse { Description = "No encontrado" };
                options.Responses["500"] = new OpenApiResponse { Description = "Error interno del servidor" };
                return Task.CompletedTask;
            });
        }
    }
}
