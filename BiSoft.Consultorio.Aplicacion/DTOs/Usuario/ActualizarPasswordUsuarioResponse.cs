namespace BiSoft.Consultorio.Aplicacion.DTOs.Usuario
{
    public class ActualizarPasswordUsuarioResponse
    {
        public Guid Id { get; set; }
        public string Password { get; set; } = string.Empty;
    }
}
