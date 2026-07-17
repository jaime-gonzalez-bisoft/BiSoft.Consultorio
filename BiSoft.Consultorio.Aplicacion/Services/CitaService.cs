using BiSoft.Consultorio.Aplicacion.DTOs.Cita;
using BiSoft.Consultorio.Dominio.Services;
using Mapster;
using Microsoft.Extensions.Logging;

namespace BiSoft.Consultorio.Aplicacion.Services
{
    public class CitaService
    {
        private readonly ILogger<CitaService> _logger;
        private readonly CitaDomainService _citaDomainService;
        public CitaService(ILogger<CitaService> logger, CitaDomainService citaDomainService)
        {
            _logger = logger;
            _citaDomainService = citaDomainService;
        }
        public async Task<RegistrarCitaResponse> RegistrarCita(Guid pacienteId, Guid doctorId, Guid salaId, DateTime fecha, string motivo, string diagnostico)
        {
            var cita = await _citaDomainService.RegistrarCita(pacienteId, doctorId, salaId, fecha, motivo, diagnostico);
            _logger.LogInformation("Cita registrada");
            return cita.Adapt<RegistrarCitaResponse>();
        }
        public async Task<ConsultarCitaResponse> ConsultarCita(Guid citaId)
        {
            var cita = await _citaDomainService.ObtenerCita(citaId);
            _logger.LogInformation("Cita obtenida con id: {citaId}", citaId);
            return cita.Adapt<ConsultarCitaResponse>();
        }
        public async Task<ActualizarFechaCitaResponse> ActualizarFechaCita(Guid citaId, DateTime fecha)
        {
            var cita = await _citaDomainService.ActualizarFecha(citaId, fecha);
            _logger.LogInformation("Cita actualizada con id: {citaId}", citaId);
            return cita.Adapt<ActualizarFechaCitaResponse>();
        }
        public async Task<ActualizarDiagnosticoCitaResponse> ActualizarDiagnosticoCita(Guid citaId, string diagnostico)
        {
            var cita = await _citaDomainService.ActualizarDiagnostico(citaId, diagnostico);
            _logger.LogInformation("Cita actualizada con id: {citaId}", citaId);
            return cita.Adapt<ActualizarDiagnosticoCitaResponse>();
        }
        public async Task<ActualizarDoctorCitaResponse> ActualizarDoctorCita(Guid citaId, Guid doctorId)
        {
            var cita = await _citaDomainService.ActualizarDoctor(citaId, doctorId);
            _logger.LogInformation("Cita actualizada con id: {citaId}", citaId);
            return cita.Adapt<ActualizarDoctorCitaResponse>();
        }
        public async Task<ActualizarSalaCitaResponse> ActualizarSalaCita(Guid citaId, Guid salaId)
        {
            var cita = await _citaDomainService.ActualizarSala(citaId, salaId);
            _logger.LogInformation("Cita actualizada con id: {citaId}", citaId);
            return cita.Adapt<ActualizarSalaCitaResponse>();
        }

        public async Task<EliminarCitaResponse> EliminarCita(Guid citaId)
        {
            var cita = await _citaDomainService.EliminarCita(citaId);
            _logger.LogInformation("Cita eliminada con id: {citaId}", citaId);
            return cita.Adapt<EliminarCitaResponse>();
        }
    }
}