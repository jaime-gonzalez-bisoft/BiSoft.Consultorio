using BiSoft.Consultorio.Dominio.Entidades;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BiSoft.Consultorio.Dominio.Repositories
{
    public interface IUsuarioRepository
    {
        Task RegistrarUsuario(Usuario usuario);
        Task GuardarCambios();
        Task<Usuario?> ObtenerUsuario(Guid usuarioId);
        IQueryable<Usuario?> ConsultarUsuario();
        Task<bool> ExisteUsername(string username);
    }
}
