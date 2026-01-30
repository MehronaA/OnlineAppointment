using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OnlineAppointment.Application;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Infrastructure;
using OnlineAppointment.Infrastructure.Persistance;
using OnlineAppointment.Infrastructure.Persistance.Seeds;
using OnlineAppointment.WebApi.Extensions;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerConfigurations();
builder.Services.AddAuthConfigurations(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddRepositories(builder.Configuration);
builder.Services.AddConnectionConfigurations(builder.Configuration);
var app = builder.Build();


try
{
    await using var scope = app.Services.CreateAsyncScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
    await DefaultSuperAdmin.SeedAsync(context);
}
catch (Exception e)
{
    Console.WriteLine($"An error occurred while seeding the db: {e.Message}");
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/superAdmin/swagger.json", "SuperAdmin API v1");
        options.SwaggerEndpoint("/swagger/admin/swagger.json", "Admin API v1");
        options.SwaggerEndpoint("/swagger/client/swagger.json", "Client API v1");
    });
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();


