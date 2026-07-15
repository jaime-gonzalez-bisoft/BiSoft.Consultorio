using BiSoft.Consultorio.Aplicacion.DTOs.Paciente;
using BiSoft.Consultorio.Dominio.Services;
using Mapster;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace BiSoft.Consultorio.Aplicacion.Services
{
    public class PacienteService
    {
        private readonly ILogger<PacienteService> _logger;
        private readonly PacienteDomainService _pacienteDomainService;
        public PacienteService(ILogger<PacienteService> logger, PacienteDomainService pacienteDomainService)
        {
            _logger = logger;
            _pacienteDomainService = pacienteDomainService;
        }
        public async Task<RegistrarPacienteResponse> RegistrarPaciente(string nombre)
        {
            var paciente = await _pacienteDomainService.RegistrarPaciente(nombre);
            _logger.LogInformation("Paciente registrado: {PacienteNombre}", paciente.Nombre);
            return paciente.Adapt<RegistrarPacienteResponse>();
        }
        public async Task<ConsultarPacienteResponse> ConsultarPaciente(Guid pacienteId)
        {
            var paciente = await _pacienteDomainService.ObtenerPaciente(pacienteId);
            _logger.LogInformation("Paciente obtenido con id {PacienteId}: ", paciente.Id);
            return paciente.Adapt<ConsultarPacienteResponse>();
        }
        public async Task<ActualizarPacienteResponse> ActualizarPaciente(Guid pacienteId, string nombre)
        {
            var paciente = await _pacienteDomainService.ActualizarPaciente(pacienteId, nombre);
            _logger.LogInformation("Paciente actualizado con id: {pacienteId}", pacienteId);
            return paciente.Adapt<ActualizarPacienteResponse>();
        }
        public async Task<EliminarPacienteResponse> EliminarPaciente(Guid pacienteId)
        {
            var doctor = await _pacienteDomainService.EliminarPaciente(pacienteId);
            _logger.LogInformation("Doctor eliminado con id: {doctorId}", pacienteId);
            return doctor.Adapt<EliminarPacienteResponse>();
        }
    }
}
