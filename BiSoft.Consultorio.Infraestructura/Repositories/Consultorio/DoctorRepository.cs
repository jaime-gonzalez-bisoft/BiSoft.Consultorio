using BiSoft.Consultorio.Dominio.Entidades;
using BiSoft.Consultorio.Dominio.Repositories;
using BiSoft.Consultorio.Infraestructura.Contexts;
using Microsoft.EntityFrameworkCore;

namespace BiSoft.Consultorio.Infraestructura.Repositories.Consultorio
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly ConsultorioContext _context;
        public DoctorRepository(ConsultorioContext context)
        {
            _context = context;
        }

        public IQueryable<Doctor?> ConsultarDoctor()
        {
            return _context.Doctores;
        }

        public Task EliminarDoctor(Doctor doctor)
        {
            _context.Doctores.Remove(doctor);
            return Task.CompletedTask;
        }

        public Task GuardarCambios()
        {
            return _context.SaveChangesAsync();
        }

        public async Task<Doctor?> ObtenerDoctor(Guid doctorId)
        {
            return await _context.Doctores.OrderBy(d => d.Id).FirstOrDefaultAsync(d => d.Id == doctorId);
        }

        public async Task RegistrarDoctor(Doctor doctor)
        {
            await _context.Doctores.AddAsync(doctor);
        }
    }
}
