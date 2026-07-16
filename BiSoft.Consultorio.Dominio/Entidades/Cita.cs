using System;

namespace BiSoft.Consultorio.Dominio.Entidades
{
    public class Cita
    {
        public Guid Id { get; }
        public DateTime Fecha { get; private set; }
        public Guid PacienteId { get; private set; }
        public Paciente Paciente { get; private set; }
        public Guid DoctorId { get; private set; }
        public Doctor Doctor { get; private set; }
        public string Motivo { get; private set; }
        public string Diagnostico { get; private set; }
        public Guid SalaId { get; private set; }
        public Sala Sala { get; private set; }
        private Cita() { }
        public Cita(DateTime fecha, Guid pacienteId, Guid doctorId, string motivo, string diagnostico, Guid salaId)
        {
            Id = Guid.NewGuid();
            Fecha = fecha;
            PacienteId = pacienteId;
            DoctorId = doctorId;
            Motivo = motivo;
            Diagnostico = diagnostico;
            SalaId = salaId;
        }
        public void ActualizarFecha(DateTime fecha)
        {
            Fecha = fecha;
        }
        public void ActualizarDoctor(Doctor doctor)
        {
            Doctor = doctor;
            DoctorId = doctor.Id;
        }
        public void ActualizarDiagnostico(string diagnostico)
        {
            Diagnostico = diagnostico;
        }
        public void ActualizarSala(Sala sala)
        {
            Sala = sala;    
            SalaId = sala.Id;
        }
    }
}
