using Microsoft.EntityFrameworkCore;
using OnlineAppointment.Domain.Entities;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace OnlineAppointment.Infrastructure.Persistance.Repositories
{
    public class DoctorRepository(ApplicationDbContext context) : IDoctorRepository
    {
        public async Task ChangeStatus(Guid id, bool status)
        {
            var item = await context.Doctors.FindAsync(id);
            item!.IsActive= status;
            return;
        }

        public async Task CreateItemAsync(Doctors doctor)
        {
            await context.Doctors.AddAsync(doctor);
            return;
        }

        public Task DeleteItemAsync(Doctors doctor)
        {
            context.Remove(doctor);
            return Task.CompletedTask;
        }

        public Task<Doctors?> GetActiveItemAsync(Guid id)
        {
            return context.Doctors.FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
        }

        public async Task<List<Doctors>> GetActiveItemsAsync()
        {
            return await context.Doctors.Where(d => d.IsActive).ToListAsync();
        }

        public async Task<Doctors?> GetItemByIdAsync(Guid id)
        {
            return await context.Doctors.FindAsync(id);
        }

        public async Task<List<Doctors>> GetItemBySpecialty(int id)
        {
            return await context.Doctors.Include(d => d.DoctorSpecialties).ThenInclude(ds => ds.Specialties)
                .Where(d =>d.IsActive && d.DoctorSpecialties.Any(ds => ds.SpecialtyId == id)).ToListAsync();
        }

        public async Task<List<Doctors>> GetItemsAsync()
        {
            return await context.Doctors.Select(d => new Doctors
            {
                Id = d.Id,
                FullName = d.FullName,
                IsActive = d.IsActive,
                CreatedAt = d.CreatedAt
            }).ToListAsync();
        }

        public async Task UpdateItemAsync(Guid id, string name)
        {
            var item = await context.Doctors.FindAsync(id);
            item!.FullName = name;
            return;
        }
    }
}