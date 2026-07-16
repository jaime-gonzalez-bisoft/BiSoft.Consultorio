using BiSoft.Consultorio.Dominio.Entidades;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BiSoft.Consultorio.Dominio.Repositories
{
    public interface ICitaRepository
    {
        Task RegistrarCita(Cita cita);
        Task GuardarCambios();
        Task<Cita?> ObtenerCita(Guid citaId);
        IQueryable<Cita?> ConsultarCita();
        Task EliminarCita(Cita cita);
    }
}
