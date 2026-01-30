using Microsoft.EntityFrameworkCore;
using OnlineAppointment.Domain.Entities;
using OnlineAppointment.Domain.Enums;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Infrastructure.Persistance.Repositories
{
    public class UserRepository(ApplicationDbContext context) : IUserRepository
    {
        public async Task ChangeItemsStatus(Guid id, bool status)
        {
            var item = await context.Users.FindAsync(id);
            item!.IsActive= status;
            return;
        }

        public async Task CreateItemAsync(User admin)
        {
            await context.Users.AddAsync(admin);
            return;
        }

        public async Task DeleteItemAsync(User admin)
        {
            context.Users.Remove(admin);
            return;
        }

        public Task<User?> GetByPhoneNumber(string phone)
        {
            return context.Users.FirstOrDefaultAsync(u => u.PhoneNumber.ToLower()==phone.Trim().ToLower());
        }

        public async Task<User?> GetItemByIdAsync(Guid id)
        {
            return await context.Users.FindAsync(id);
        }

        public async Task<List<User>> GetItemsAsync()
        {
            return await context.Users.Select(a => new User
            {
                Id = a.Id,
                PhoneNumber = a.PhoneNumber,
                PasswordHash = a.PasswordHash,
                CreatedAt = a.CreatedAt,
                IsActive = a.IsActive
            }).ToListAsync();
        }

        public async Task<User?> GetUserByDoctorId(Guid id)
        {
            return await context.Users.FirstOrDefaultAsync(u => u.DoctorId == id);
        }

        public async Task UpdateItemAsync(Guid id, AdminStatus status)
        {
            var item= await context.Users.FindAsync(id);
            item!.Status= status;
            return;
        }
    }
}
