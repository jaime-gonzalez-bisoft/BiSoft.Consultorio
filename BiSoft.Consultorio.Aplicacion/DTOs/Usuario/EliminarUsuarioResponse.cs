namespace BiSoft.Consultorio.Aplicacion.DTOs.Usuario
{
    public class EliminarUsuarioResponse
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
    }
}
