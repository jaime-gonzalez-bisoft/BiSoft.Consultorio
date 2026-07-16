using BiSoft.Consultorio.Dominio.Entidades.Base;

namespace BiSoft.Consultorio.Dominio.Entidades
{
    public class Paciente : Persona
    {

        private Paciente() { }
        public Paciente(string nombre) : base(nombre)
        {
        }
    }
}
