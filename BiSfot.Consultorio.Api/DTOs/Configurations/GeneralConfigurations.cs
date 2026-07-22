namespace BiSfot.Consultorio.Api.DTOs.Configurations
{
    public record GeneralConfigurations
    (
        string ConsultorioConnectionString,
        string UsuarioConnectionString,
        int RateLimit,
        JwtConfiguration JWT
    );
}
