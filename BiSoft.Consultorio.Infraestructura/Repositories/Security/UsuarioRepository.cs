using BiSoft.Consultorio.Dominio.Entidades;
using BiSoft.Consultorio.Dominio.Repositories;
using BiSoft.Consultorio.Infraestructura.Contexts;
using Microsoft.EntityFrameworkCore;

namespace BiSoft.Consultorio.Infraestructura.Repositories.Security
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly UsuarioContext _context;
        public UsuarioRepository(UsuarioContext context)
        {
            _context = context;
        }

        public IQueryable<Usuario?> ConsultarUsuario()
        {
            return _context.Usuarios.Where(u => u.Status);
        }

        public async Task<bool> ExisteUsername(string username)
        {
            return await _context.Usuarios.AnyAsync(u => u.Username.ToLower() == username.ToLower());

        }


        public Task GuardarCambios()
        {
            return _context.SaveChangesAsync();
        }

        public async Task<Usuario?> ObtenerUsuario(Guid usuarioId)
        {
            return await _context.Usuarios.OrderBy(d => d.Id).FirstOrDefaultAsync(d => d.Id == usuarioId && d.Status);
        }

        public async Task RegistrarUsuario(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
        }
    }
}
