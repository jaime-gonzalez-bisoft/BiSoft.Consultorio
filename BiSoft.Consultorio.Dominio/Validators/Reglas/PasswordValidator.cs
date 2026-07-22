using System;
using System.Linq;

namespace BiSoft.Consultorio.Dominio.Validators.Reglas
{
    public static class PasswordValidator
    {
        public static string ValidatePassword(this string password, string propertyName)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException($"{propertyName} es obligatorio.", propertyName);

            if (password.Length < 8)
                throw new ArgumentException($"{propertyName} debe tener al menos 8 caracteres.", propertyName);

            if (password.Length > 100)
                throw new ArgumentException($"{propertyName} no puede exceder los 100 caracteres.", propertyName);

            if (!password.Any(char.IsUpper))
                throw new ArgumentException($"{propertyName} debe contener al menos una letra mayúscula.", propertyName);

            if (!password.Any(char.IsLower))
                throw new ArgumentException($"{propertyName} debe contener al menos una letra minúscula.", propertyName);

            if (!password.Any(char.IsDigit))
                throw new ArgumentException($"{propertyName} debe contener al menos un número.", propertyName);

            const string caracteresEspeciales = "!@#$%^&*()_+-=[]{}|;':\",.<>?/`~\\";

            if (!password.Any(c => caracteresEspeciales.Contains(c)))
                throw new ArgumentException($"{propertyName} debe contener al menos un carácter especial.", propertyName);

            return password;
        }
    }
}