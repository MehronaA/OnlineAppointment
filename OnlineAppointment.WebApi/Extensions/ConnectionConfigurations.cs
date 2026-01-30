using Microsoft.EntityFrameworkCore;
using OnlineAppointment.Infrastructure.Persistance;

namespace OnlineAppointment.WebApi.Extensions
{
    public static class ConnectionConfigurations
    {
        public static void AddConnectionConfigurations(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));
        }
    }

}
