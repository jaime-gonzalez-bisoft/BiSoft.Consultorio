using BiSoft.Consultorio.Dominio.Entidades;
using BiSoft.Consultorio.Dominio.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BiSoft.Consultorio.Dominio.Services
{
    public class CitaDomainService
    {
        private readonly ILogger<CitaDomainService> _logger;
        private readonly ICitaRepository _citaRepository;
        private readonly CitaAvailabilityValidator _availabilityValidator;
        public CitaDomainService(ILogger<CitaDomainService> logger, ICitaRepository citaRepository, CitaAvailabilityValidator availabilityValidator)
        {
            _logger = logger;
            _citaRepository = citaRepository;
            _availabilityValidator = availabilityValidator;
        }
        public async Task<Cita> RegistrarCita(Guid pacienteId, Guid doctorId, Guid salaId, DateTime fecha, string motivo, string diagnostico)
        {
            await _availabilityValidator.Validate(pacienteId, doctorId, salaId, fecha);
            var cita = new Cita(pacienteId, doctorId, salaId, fecha, motivo, diagnostico);
            await _citaRepository.RegistrarCita(cita);
            await _citaRepository.GuardarCambios();
            _logger.LogInformation("Cita registrada");
            return await ObtenerCita(cita.Id);
        }
        public async Task<Cita> ActualizarFecha(Guid citaId, DateTime fecha)
        {
            var cita = await ObtenerCita(citaId);
            await _availabilityValidator.Validate(cita.PacienteId, cita.DoctorId, cita.SalaId, fecha, cita.Id);
            cita.ActualizarFecha(fecha);
            await _citaRepository.GuardarCambios();
            _logger.LogInformation("Fecha actualizada: {CitaFecha}", cita.Fecha);
            return cita;
        }
        public async Task<Cita> ActualizarDiagnostico(Guid citaId, string Diagnostico)
        {
            var cita = await ObtenerCita(citaId);
            cita.ActualizarDiagnostico(Diagnostico);
            await _citaRepository.GuardarCambios();
            _logger.LogInformation("Diagnostico actualizado");
            return cita;
        }
        public async Task<Cita> ActualizarDoctor(Guid citaId, Guid doctorId)
        {
            var cita = await ObtenerCita(citaId);
            await _availabilityValidator.Validate(cita.PacienteId, doctorId, cita.SalaId, cita.Fecha, cita.Id);
            cita.ActualizarDoctor(doctorId);
            await _citaRepository.GuardarCambios();
            _logger.LogInformation("Doctor actualizado");
            return cita;
        }
        public async Task<Cita> ActualizarSala(Guid citaId, Guid salaId)
        {
            var cita = await ObtenerCita(citaId);
            await _availabilityValidator.Validate(cita.PacienteId, cita.DoctorId, salaId, cita.Fecha, cita.Id);
            cita.ActualizarSala(salaId);
            await _citaRepository.GuardarCambios();
            _logger.LogInformation("Sala actualizada");
            return cita;
        }
        public async Task<Cita> ObtenerCita(Guid citaId)
        {
            var cita = await _citaRepository.ObtenerCita(citaId) ?? throw new KeyNotFoundException($"No se encontro la cita con id {citaId}");
            _logger.LogInformation("Cita obtenida");
            return cita;
        }
        public IQueryable<Cita> ConsultarCita()
        {
            var citas = _citaRepository.ConsultarCita();
            _logger.LogInformation("Consulta de citas realizada.");
            return citas;
        }
        public async Task<Cita> EliminarCita(Guid citaId)
        {
            var cita = await ObtenerCita(citaId);
            cita.ActualizarStatus(false);
            await _citaRepository.GuardarCambios();
            _logger.LogInformation("Cita eliminada");
            return cita;
        }
    }
}
