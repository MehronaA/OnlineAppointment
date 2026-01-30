using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Entities;
using OnlineAppointment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Infrastructure.Persistance.Seeds
{
    public class DefaultSuperAdmin
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            
            var admin = await context.Users.FirstOrDefaultAsync(user => user.PhoneNumber == "100100100");
            if (admin != null) return;
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("superadmin");

            var newUser = new User
            {
                PhoneNumber = "100100100",
                Status = AdminStatus.SuperAdmin,
                PasswordHash = passwordHash,
                DoctorId=null,
                IsActive=true,
                CreatedAt=DateTimeOffset.UtcNow
            };
            await context.Users.AddAsync(newUser);
            await context.SaveChangesAsync();
        }
    }
}
