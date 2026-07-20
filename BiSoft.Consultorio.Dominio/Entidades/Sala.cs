using BiSoft.Consultorio.Dominio.Validators;
using System;

namespace BiSoft.Consultorio.Dominio.Entidades
{
    public class Sala
    {
        public Guid Id { get; }
        public string Nombre { get; private set; }
        public bool Status { get; private set; }
        private Sala() { }
        public Sala(string nombre)
        {
            Id = Guid.NewGuid();
            Nombre = nombre.ValidateEmptyOrWhitespace(nameof(Nombre));
            Status = true;
        }
        public void Actualizar(string nombre)
        {
            Nombre = nombre.ValidateEmptyOrWhitespace(nameof(Nombre));
        }
        public void ActualizarStatus(bool status)
        {
            Status = status;
        }
    }
}
