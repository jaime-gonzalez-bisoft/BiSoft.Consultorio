namespace BiSfot.Consultorio.Api.DTOs.Cita
{
    public class RegistrarCitaRequest
    {
        public Guid PacienteId { get; set; }
        public Guid DoctorId { get; set; }
        public Guid SalaId { get; set; }
        public DateTime Fecha { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public string Diagnostico { get; set; } = string.Empty;
    }
}
