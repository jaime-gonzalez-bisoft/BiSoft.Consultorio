using BiSoft.Consultorio.Dominio.Entidades;
using BiSoft.Consultorio.Infraestructura.Mapping.Seguridad.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BiSoft.Consultorio.Infraestructura.Contexts
{
    public class UsuarioContext : DbContext
    {
        public DbSet<Usuario> Usuarios { get; set; }
        public UsuarioContext(DbContextOptions<UsuarioContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsuarioSqliteConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}
