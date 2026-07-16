using BiSoft.Consultorio.Dominio.Validators.Entidades.Base;
using System;

namespace BiSoft.Consultorio.Dominio.Entidades.Base
{
    public abstract class Persona
    {
        public Guid Id { get; }
        public string Nombre { get; private set; }
        public bool Status { get; private set; }
        protected Persona() { }
        protected Persona(string nombre)
        {
            Id = Guid.NewGuid();
            Nombre = nombre.ValidateNombre();
            Status = true;
        }
        public void Actualizar(string nombre)
        {
            Nombre = nombre.ValidateNombre();
        }
        public void ActualizarStatus(bool status)
        {
            Status = status;
        }
    }
}
