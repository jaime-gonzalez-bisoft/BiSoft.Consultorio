using BiSoft.Consultorio.Dominio.Entidades;
using BiSoft.Consultorio.Dominio.Repositories;
using BiSoft.Consultorio.Infraestructura.Contexts;
using Microsoft.EntityFrameworkCore;

namespace BiSoft.Consultorio.Infraestructura.Repositories.Consultorio
{
    public class CitaRepository : ICitaRepository
    {
        private readonly ConsultorioContext _context;
        public CitaRepository(ConsultorioContext context)
        {
            _context = context;
        }

        public IQueryable<Cita> ConsultarCita()
        {
            return _context.Citas.Include(c => c.Paciente).Include(c => c.Doctor).Include(c => c.Sala).Where(c => c.Status);
        }

        public Task GuardarCambios()
        {
            return _context.SaveChangesAsync();
        }

        public async Task<Cita> ObtenerCita(Guid citaId)
        {
            return await _context.Citas.Include(c => c.Paciente).Include(c => c.Doctor).Include(c => c.Sala).FirstOrDefaultAsync(c => c.Id == citaId && c.Status);
        }

        public async Task RegistrarCita(Cita cita)
        {
            await _context.Citas.AddAsync(cita);
        }
        public async Task<bool> ExisteCitaDoctor(
        Guid doctorId,
        DateTime fecha,
        Guid? excluirCitaId = null)
        {
            return await _context.Citas.AnyAsync(c =>
                c.Status &&
                c.DoctorId == doctorId &&
                c.Fecha == fecha &&
                (!excluirCitaId.HasValue || c.Id != excluirCitaId.Value));
        }

        public async Task<bool> ExisteCitaPaciente(
        Guid pacienteId,
        DateTime fecha,
        Guid? excluirCitaId = null)
        {
            return await _context.Citas.AnyAsync(c =>
                c.Status &&
                c.PacienteId == pacienteId &&
                c.Fecha == fecha &&
                (!excluirCitaId.HasValue || c.Id != excluirCitaId.Value));
        }

        public async Task<bool> ExisteCitaSala(
        Guid salaId,
        DateTime fecha,
        Guid? excluirCitaId = null)
        {
            return await _context.Citas.AnyAsync(c =>
                c.Status &&
                c.SalaId == salaId &&
                c.Fecha == fecha &&
                (!excluirCitaId.HasValue || c.Id != excluirCitaId.Value));
        }
    }
}
