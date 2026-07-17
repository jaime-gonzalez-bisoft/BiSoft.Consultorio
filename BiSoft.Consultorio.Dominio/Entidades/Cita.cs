using BiSoft.Consultorio.Dominio.Validators;
using BiSoft.Consultorio.Dominio.Validators.Entidades;
using System;

namespace BiSoft.Consultorio.Dominio.Entidades
{
    public class Cita
    {
        public Guid Id { get; }
        public Guid PacienteId { get; private set; }
        public Guid DoctorId { get; private set; }
        public Guid SalaId { get; private set; }
        public DateTime Fecha { get; private set; }
        public Paciente Paciente { get; private set; }
        public Doctor Doctor { get; private set; }
        public Sala Sala { get; private set; }
        public string Motivo { get; private set; }
        public string Diagnostico { get; private set; }
        public bool Status { get; private set; }
        private Cita() { }
        public Cita(Guid pacienteId, Guid doctorId, Guid salaId, DateTime fecha, string motivo, string diagnostico)
        {
            Id = Guid.NewGuid();
            PacienteId = pacienteId.ValidateGuid("pacienteId");
            DoctorId = doctorId.ValidateGuid("doctorId");
            SalaId = salaId.ValidateGuid("salaId");
            Fecha = fecha.ValidateFecha();
            Motivo = motivo.ValidateMotivo();
            Diagnostico = diagnostico.ValidateDiagnostico();
            Status = true;
        }
        public void ActualizarFecha(DateTime fecha)
        {
            Fecha = fecha.ValidateFecha();
        }
        public void ActualizarDiagnostico(string diagnostico)
        {
            Diagnostico = diagnostico.ValidateDiagnostico();
        }
        public void ActualizarDoctor(Guid doctorId)
        {
            DoctorId = doctorId.ValidateGuid("doctorId");
        }
        public void ActualizarSala(Guid salaId)
        {
            SalaId = salaId.ValidateGuid("doctorId");
        }
        public void ActualizarStatus(bool status)
        {
            Status = status;
        }
    }
}
