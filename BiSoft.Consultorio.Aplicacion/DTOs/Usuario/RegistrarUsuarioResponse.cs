namespace BiSoft.Consultorio.Aplicacion.DTOs.Usuario
{
    public class RegistrarUsuarioResponse
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password {  get; set; } = string.Empty;
    }
}
