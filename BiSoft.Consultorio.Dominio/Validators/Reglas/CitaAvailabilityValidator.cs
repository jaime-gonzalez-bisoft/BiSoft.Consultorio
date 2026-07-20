using BiSoft.Consultorio.Dominio.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CitaAvailabilityValidator
{
    private readonly ICitaRepository _citaRepository;
    private readonly IPacienteRepository _pacienteRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly ISalaRepository _salaRepository;
    public CitaAvailabilityValidator(ICitaRepository citaRepository, IPacienteRepository pacienteRepository, IDoctorRepository doctorRepository, ISalaRepository salaRepository)
    {
        _citaRepository = citaRepository;
        _pacienteRepository = pacienteRepository;
        _doctorRepository = doctorRepository;
        _salaRepository = salaRepository;
    }
    public async Task Validate(
        Guid pacienteId,
        Guid doctorId,
        Guid salaId,
        DateTime fecha,
        Guid? citaId = null)
    {
        var paciente = await _pacienteRepository.ObtenerPaciente(pacienteId);
        var doctor = await _doctorRepository.ObtenerDoctor(doctorId);
        var sala = await _salaRepository.ObtenerSala(salaId);
        if (paciente == null)
            throw new KeyNotFoundException($"No se encontró un paciente con el ID {pacienteId}");
        if (doctor == null)
            throw new KeyNotFoundException($"No se encontró un doctor con el ID {doctorId}");
        if (sala == null)
            throw new KeyNotFoundException($"No se encontró una sala con el ID {salaId}");
        if (await _citaRepository.ExisteCitaDoctor(doctorId, fecha, citaId))
            throw new ArgumentException("El doctor no está disponible en este horario.");
        if (await _citaRepository.ExisteCitaPaciente(pacienteId, fecha, citaId))
            throw new ArgumentException("El paciente ya tiene una cita en este horario.");
        if (await _citaRepository.ExisteCitaSala(salaId, fecha, citaId))
            throw new ArgumentException("La sala ya está ocupada en este horario.");
    }
}