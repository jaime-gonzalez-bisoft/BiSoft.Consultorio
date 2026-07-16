using BiSoft.Consultorio.Aplicacion.Services;
using BiSoft.Consultorio.Dominio.Repositories;
using BiSoft.Consultorio.Dominio.Services;
using BiSoft.Consultorio.Infraestructura.Repositories.Consultorio;

namespace BiSfot.Consultorio.Api.Extensions
{
    public static class ServiceExtensions
    {
        public static void AddCustomServices(this IServiceCollection services)
        {
            services.AddScoped<SalaService>();
            services.AddScoped<DoctorService>();
            services.AddScoped<PacienteService>();
            services.AddScoped<SalaDomainService>();
            services.AddScoped<DoctorDomainService>();
            services.AddScoped<PacienteDomainService>();
            services.AddScoped<ISalaRepository, SalaRepository>();
            services.AddScoped<IDoctorRepository, DoctorRepository>();
            services.AddScoped<IPacienteRepository, PacienteRepository>();
        }
    }
}
