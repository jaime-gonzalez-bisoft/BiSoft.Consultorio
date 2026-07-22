namespace BiSfot.Consultorio.Api.DTOs.Configurations
{
    public record JwtConfiguration(string Audience, string Issuer, string SecretKey, int TimeLimiting);
}
