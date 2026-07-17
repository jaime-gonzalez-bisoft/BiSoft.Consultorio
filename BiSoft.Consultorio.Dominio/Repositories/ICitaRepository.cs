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
        Task<Cita> ObtenerCita(Guid citaId);
        IQueryable<Cita> ConsultarCita();
        Task<bool> ExisteCitaDoctor(Guid doctorId, DateTime fecha, Guid? excluirCitaId = null);
        Task<bool> ExisteCitaPaciente(Guid pacienteId, DateTime fecha, Guid? excluirCitaId = null);
        Task<bool> ExisteCitaSala(Guid salaId, DateTime fecha, Guid? excluirCitaId = null);
    }
}