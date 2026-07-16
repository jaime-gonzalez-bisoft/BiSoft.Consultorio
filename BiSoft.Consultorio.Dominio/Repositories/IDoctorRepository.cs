using BiSoft.Consultorio.Dominio.Entidades;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BiSoft.Consultorio.Dominio.Repositories
{
    public interface IDoctorRepository
    {
        Task RegistrarDoctor(Doctor doctor);
        Task GuardarCambios();
        Task<Doctor?> ObtenerDoctor(Guid doctorId);
        IQueryable<Doctor?> ConsultarDoctor();
    }
}
