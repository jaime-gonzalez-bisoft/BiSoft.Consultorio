using BiSoft.Consultorio.Dominio.Validators;
using BiSoft.Consultorio.Dominio.Validators.Reglas;
using System;

namespace BiSoft.Consultorio.Dominio.Entidades
{
    public class Usuario
    {
        public Guid Id { get; }
        public string Nombre { get; private set; }
        public string Username { get; private set; }
        public string Password { get; private set; }
        public bool Status { get; private set; }
        private Usuario() { }
        public Usuario(string nombre, string username, string password)
        {
            Nombre = nombre.ValidateEmptyOrWhitespace(nameof(Nombre));
            Username = username.ValidateEmptyOrWhitespace(nameof(Username));
            Password = password.ValidatePassword(nameof(Password));
            Status = true;
        }
        public void ActualizarNombre(string nombre)
        {
            Nombre = nombre.ValidateEmptyOrWhitespace(nameof(Nombre));
        }
        public void ActualizarUsername(string username)
        {
            Username = username.ValidateEmptyOrWhitespace(nameof(Username));
        }
        public void ActualizarPassword(string password)
        {
            Password = password.ValidatePassword(nameof(Password));
        }
        public void ActualizarStatus(bool status)
        {
            Status = status;
        }
    }
}
