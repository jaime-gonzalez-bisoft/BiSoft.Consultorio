using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BiSoft.Consultorio.Dominio.Entidades;

namespace BiSoft.Consultorio.Infraestructura.Mapping.Consultorio.Sqlite
{
    internal class CitaSqliteConfiguration : IEntityTypeConfiguration<Cita>
    {
        public void Configure(EntityTypeBuilder<Cita> builder)
        {
            builder.ToTable("Citas")
                .HasKey(c => c.Id);

            builder.HasOne(c => c.Paciente)
                .WithMany()
                .HasForeignKey(c => c.PacienteId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.Doctor)
                .WithMany()
                .HasForeignKey(c => c.DoctorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.Sala)
                .WithMany()
                .HasForeignKey(c => c.SalaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(d => d.Id)
                .HasColumnName("Id")
                .HasColumnType("TEXT")
                .IsRequired();

            builder.Property(d => d.Fecha)
                .HasColumnName("Fecha")
                .HasColumnType("TEXT")
                .IsRequired();

            builder.Property(d => d.Motivo)
                .HasColumnName("Motivo")
                .HasColumnType("TEXT")
                .IsRequired();

            builder.Property(d => d.Diagnostico)
                .HasColumnName("Diagnostico")
                .HasColumnType("TEXT")
                .IsRequired();

            builder.Property(d => d.DoctorId)
                .HasColumnName("DoctorId")
                .HasColumnType("TEXT")
                .IsRequired();

            builder.Property(d => d.PacienteId)
                .HasColumnName("PacienteId")
                .HasColumnType("TEXT")
                .IsRequired();

            builder.Property(d => d.SalaId)
                .HasColumnName("SalaId")
                .HasColumnType("TEXT")
                .IsRequired();
        }
    }
}
