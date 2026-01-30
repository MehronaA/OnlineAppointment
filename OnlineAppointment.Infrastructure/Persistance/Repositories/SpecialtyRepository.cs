using Microsoft.EntityFrameworkCore;
using OnlineAppointment.Domain.Entities;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OnlineAppointment.Infrastructure.Persistance.Repositories
{
    public class SpecialtyRepository(ApplicationDbContext context) : ISpecialtyRepository
    {
        public async Task<Specialties> ChangeStatusAsync(int id, bool status)
        {
            var item = await context.Specialties.FindAsync(id);
            item!.IsActive = status;
            await context.SaveChangesAsync();
            return item;
        }

        public async Task CreateItemAsync(Specialties specialties)
        {
            await context.Specialties.AddAsync(specialties);
            return;
        }

        public async Task DeleteItemAsync(Specialties specialties)
        {
            context.Specialties.Remove(specialties); 
            await context.SaveChangesAsync();
            return;
        }

        public async Task<List<Specialties>> GetAllItemsAsync()
        {
            return await context.Specialties.Select(s => new Specialties
            {
                Id = s.Id,
                Name = s.Name,
                IsActive = s.IsActive,
                CreatedAt = s.CreatedAt
            }).ToListAsync();
        }

        public async Task<Specialties?> GetItemByIdAsync(int id)
        {
            return await context.Specialties.FindAsync(id);
        }

        public Task<Specialties?> GetItemByNameAsync(string name)
        {
            return context.Specialties.FirstOrDefaultAsync(s => s.Name.ToLower() == name.Trim().ToLower());
        }

        public async Task UpdateItemAsync(int id, string name)
        {
            var item = await context.Specialties.FindAsync(id);
            item!.Name = name;
            return;
        }
    }
}
