using System;

namespace BiSoft.Consultorio.Dominio.Validators
{
    public static class GuidValidator
    {
        public static Guid ValidateGuid(this Guid id, string fieldName)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException(
                    $"El campo {fieldName} es obligatorio.");
            }
            return id;
        }
    }
}