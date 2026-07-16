using System;
using System.Net.NetworkInformation;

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
            Nombre = nombre;
            Status = true;
        }
        public void Actualizar(string nombre)
        {
            Nombre = nombre;
        }
        public void ActualizarStatus(bool status)
        {
            Status = status;
        }
    }
}
