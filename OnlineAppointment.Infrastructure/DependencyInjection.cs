using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using OnlineAppointment.Infrastructure.Persistance.Auth;
using OnlineAppointment.Infrastructure.Persistance.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Infrastructure
{
    public static class DependencyInjection
    {
        public static void AddRepositories(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IJWTService, JWTRepository>();

            services.AddScoped<IAppointmentRepository,AppointmentRepository>();

            services.AddScoped<IDoctorRepository, DoctorRepository>();

            services.AddScoped<IDoctorScheduleExceptionRepository,DoctorScheduleExceptionRepository>();

            services.AddScoped<IDoctorSpecialtyRepository,DoctorSpecialtyRepository>();

            services.AddScoped<IDoctorWorkingHourRepository, DoctorWorkingHourRepository>();

            services.AddScoped<ISpecialtyRepository, SpecialtyRepository>();

            services.AddScoped<IUserRepository, UserRepository>();

            services.Configure<JwtSettings>(configuration.GetSection("Jwt"));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

        }

    }
}
