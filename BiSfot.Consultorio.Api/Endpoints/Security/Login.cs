using BiSfot.Consultorio.Api.DTOs.Configurations;
using BiSfot.Consultorio.Api.DTOs.Security;
using BiSoft.Consultorio.Dominio.Security;
using BiSoft.Consultorio.Dominio.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BiSfot.Consultorio.Api.Endpoints.Security
{
    public static class Login
    {
        private const string ENDPOINT_NAME = "Login";

        public static RouteGroupBuilder MapLogin(this RouteGroupBuilder group)
        {
            group.MapPost("login", [AllowAnonymous] async (JwtConfiguration jwtConfiguration, UsuarioDomainService usuarioService, [FromBody] LoginRequest request, CancellationToken ct) =>
            {
                var usuario = usuarioService.ConsultarUsuario().FirstOrDefault(u => u.Username == request.Usuario);
                if (usuario == null)
                    return Results.Unauthorized();
                var passwordService = new PasswordService();
                var passwordValido = passwordService.Verify(request.Password, usuario.Password);
                if (!passwordValido)
                    return Results.Unauthorized();
                var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfiguration.SecretKey));
                var credentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
                var tokenOptions = new JwtSecurityToken(
                    issuer: jwtConfiguration.Issuer,
                    audience: jwtConfiguration.Audience,
                    expires: DateTime.Now.AddMinutes(jwtConfiguration.TimeLimiting),
                    signingCredentials: credentials,
                    claims: new List<Claim>
                    {
                        new Claim("username", usuario.Username),
                        new Claim("usuarioId", usuario.Id.ToString())
                    }
                );
                var token = new JwtSecurityTokenHandler().WriteToken(tokenOptions);
                return Results.Ok(new LoginResponse
                {
                    Token = token
                });
            })
            .Produces<LoginResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .WithDescription("Permite iniciar sesion.")
            .WithSummary(ENDPOINT_NAME)
            .WithName(ENDPOINT_NAME);
            return group;
        }
    }
}