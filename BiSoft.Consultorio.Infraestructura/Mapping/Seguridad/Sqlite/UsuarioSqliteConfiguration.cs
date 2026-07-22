using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BiSoft.Consultorio.Dominio.Entidades;

namespace BiSoft.Consultorio.Infraestructura.Mapping.Seguridad.Sqlite
{
    internal class UsuarioSqliteConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuarios")
                .HasKey(d => d.Id);

            builder.HasIndex(x => x.Username)
                .IsUnique();

            builder.Property(d => d.Id)
                .HasColumnName("Id")
                .HasColumnType("TEXT")
                .IsRequired();

            builder.Property(d => d.Nombre)
                .HasColumnName("Nombre")
                .HasColumnType("TEXT")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(d => d.Username)
                .HasColumnName("Username")
                .HasColumnType("TEXT")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(d => d.Password)
                .HasColumnName("Password")
                .HasColumnType("TEXT")
                .HasMaxLength(500)
                .IsRequired();
        }
    }
}
