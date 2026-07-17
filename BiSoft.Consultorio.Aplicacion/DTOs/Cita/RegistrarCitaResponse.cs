using BiSoft.Consultorio.Aplicacion.DTOs.Doctor;
using BiSoft.Consultorio.Aplicacion.DTOs.Paciente;
using BiSoft.Consultorio.Aplicacion.DTOs.Sala;

namespace BiSoft.Consultorio.Aplicacion.DTOs.Cita
{
    public class RegistrarCitaResponse
    {
        public Guid Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public string Diagnostico { get; set; } = string.Empty;
        public ConsultarPacienteResponse Paciente { get; set; } = null!;
        public ConsultarDoctorResponse Doctor { get; set; } = null!;
        public ConsultarSalaResponse Sala { get; set; } = null!;
    }
}
