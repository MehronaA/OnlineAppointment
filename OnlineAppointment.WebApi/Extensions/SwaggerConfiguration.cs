using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;

namespace OnlineAppointment.WebApi.Extensions
{
    public static class SwaggerConfiguration
    {
        public static void AddSwaggerConfigurations(this IServiceCollection services)
        {
            services.AddSwaggerGen(static options =>
            {
                options.SwaggerDoc("superAdmin", new OpenApiInfo
                {
                    Title = "SuperAdmin API",
                    Version = "v1",
                    Description = "API для суперадмина",
                    Contact = new OpenApiContact
                    {
                        Name = "Mehrona Asoeva",
                        Email = "asoevamehrona9@gmail.com"
                    }
                });

                options.SwaggerDoc("client", new OpenApiInfo
                {
                    Title = "Client API",
                    Version = "v1",
                    Description = "API для клиентской части ",
                    Contact = new OpenApiContact
                    {
                        Name = "Mehrona Asoeva",
                        Email = "asoevamehrona9@gmail.com"
                    }
                });

                options.SwaggerDoc("admin", new OpenApiInfo
                {
                    Title = "Admin API",
                    Version = "v1",
                    Description = "API для административной панели",
                    Contact = new OpenApiContact
                    {
                        Name = "Mehrona Asoeva",
                        Email = "asoevamehrona9@gmail.com"
                    }
                });

               
            });
        }
    }
}
