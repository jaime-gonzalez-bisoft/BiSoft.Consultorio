using BiSoft.Consultorio.Aplicacion.DTOs.Sala;
using BiSoft.Consultorio.Dominio.Services;
using Mapster;
using Microsoft.Extensions.Logging;

namespace BiSoft.Consultorio.Aplicacion.Services
{
    public class SalaService
    {
        private readonly ILogger<SalaService> _logger;
        private readonly SalaDomainService _salaDomainService;
        public SalaService(ILogger<SalaService> logger, SalaDomainService salaDomainService)
        {
            _logger = logger;
            _salaDomainService = salaDomainService;
        }
        public async Task<RegistrarSalaResponse> RegistrarSala(string nombre)
        {
            var sala = await _salaDomainService.RegistrarSala(nombre);
            _logger.LogInformation("Sala registrada: {SalaNombre}", sala.Nombre);
            return sala.Adapt<RegistrarSalaResponse>();
        }
        public async Task<ConsultarSalaResponse> ConsultarSala(Guid salaId)
        {
            var sala = await _salaDomainService.ObtenerSala(salaId);
            _logger.LogInformation("Sala obtenida con id: {salaId}", salaId);
            return sala.Adapt<ConsultarSalaResponse>();
        }
        public async Task<ActualizarSalaResponse> ActualizarSala(Guid salaId, string nombre)
        {
            var sala = await _salaDomainService.ActualizarSala(salaId, nombre);
            _logger.LogInformation("Sala actualizada con id: {salaId}", salaId);
            return sala.Adapt<ActualizarSalaResponse>();
        }
        public async Task<EliminarSalaResponse> EliminarSala(Guid salaId)
        {
            var sala = await _salaDomainService.EliminarSala(salaId);
            _logger.LogInformation("Sala eliminada con id: {salaId}", salaId);
            return sala.Adapt<EliminarSalaResponse>();
        }
    }
}
