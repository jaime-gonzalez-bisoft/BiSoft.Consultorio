using BiSfot.Consultorio.Api.DTOs.Configurations;

namespace BiSfot.Consultorio.Api.Extensions
{
    public static class ConfigurationExtensions
    {
        public static GeneralConfigurations GetGeneralConfigurations(this IConfiguration configuration)
        {
            var consultorioConnectionString = configuration.GetConnectionString("Consultorio");
            var usuarioConnectionString = configuration.GetConnectionString("Usuario");
            var rateLimit = configuration.GetValue<int>("RateLimiting");
            var jwtConfig = configuration.GetJwtConfiguration();

            return new GeneralConfigurations(consultorioConnectionString, usuarioConnectionString, rateLimit, jwtConfig);
        }

        private static string GetConnectionString(this IConfiguration configuration, string connectionName)
        {
            return configuration[$"DatabaseConnections:{connectionName}:ConnectionString"];
        }
        private static JwtConfiguration GetJwtConfiguration(this IConfiguration configuration)
        {
            var issuer = configuration["Jwt:Issuer"];
            var audience = configuration["Jwt:Audience"];
            var secretKey = configuration["Jwt:SecretKey"];
            var timeLimiter = configuration.GetValue<int>("Jwt:TimeLimiting");
            var authConfig = new JwtConfiguration(audience, issuer, secretKey, timeLimiter);
            return authConfig;
        }
    }
}
