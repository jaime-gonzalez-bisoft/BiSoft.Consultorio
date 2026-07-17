using System;

namespace BiSoft.Consultorio.Dominio.Validators.Entidades
{
    public static class CitaValidator
    {
        public static DateTime ValidateFecha(this DateTime fecha)
        {
            var fechaParametro = "fecha";
            if (fecha == default)
                throw new ArgumentException("La fecha es obligatoria.", fechaParametro);
            if (fecha < DateTime.Now)
                throw new ArgumentException("La fecha de la cita no puede estar en el pasado.", fechaParametro);
            return fecha;
        }
        public static string ValidateMotivo(this string motivo)
        {
            var motivoParametro = "motivo";
            motivo = motivo.ValidateEmptyOrWhitespace(motivoParametro)
                           .Trim()
                           .ValidateLength(motivoParametro, 5, 500);
            return motivo;
        }
        public static string ValidateDiagnostico(this string diagnostico)
        {
            var diagnosticoParametro = "diagnostico";
            diagnostico = diagnostico.ValidateEmptyOrWhitespace(diagnosticoParametro)
                                     .Trim()
                                     .ValidateLength(diagnosticoParametro, 5, 500);
            return diagnostico;
        }
    }
}
