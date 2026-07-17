using BiSoft.Consultorio.Dominio.Repositories;
using System;
using System.Threading.Tasks;

public class CitaAvailabilityValidator
{
    private readonly ICitaRepository _repository;
    public CitaAvailabilityValidator(ICitaRepository repository)
    {
        _repository = repository;
    }
    public async Task Validate(
        Guid pacienteId,
        Guid doctorId,
        Guid salaId,
        DateTime fecha,
        Guid? citaId = null)
    {
        if (await _repository.ExisteCitaDoctor(doctorId, fecha, citaId))
            throw new Exception("El doctor no está disponible.");
        if (await _repository.ExisteCitaPaciente(pacienteId, fecha, citaId))
            throw new Exception("El paciente ya tiene cita.");
        if (await _repository.ExisteCitaSala(salaId, fecha, citaId))
            throw new Exception("La sala está ocupada.");
    }
}