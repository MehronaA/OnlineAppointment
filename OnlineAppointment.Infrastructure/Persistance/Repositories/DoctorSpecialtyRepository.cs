using Microsoft.EntityFrameworkCore;
using OnlineAppointment.Application.DoctorSpecialty.DTOs;
using OnlineAppointment.Domain.DTOs;
using OnlineAppointment.Domain.Entities;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Infrastructure.Persistance.Repositories
{
    public class DoctorSpecialtyRepository(ApplicationDbContext context) : IDoctorSpecialtyRepository
    {
        public async Task CreateItemAsync(DoctorSpecialties doctorSpecialties)
        {
            
            await context.DoctorSpecialties.AddAsync(doctorSpecialties);
            return;
            
            
        }

        public Task DeleteItemAsync(DoctorSpecialties doctorSpecialties)
        {
            context.Remove(doctorSpecialties);
            return Task.CompletedTask;

        }

        public async Task<bool> ExistAsync(Guid doctorId, int specialtyId)
        {
            return await context.DoctorSpecialties.AnyAsync(x => x.DoctorId == doctorId && x.SpecialtyId == specialtyId);
        }


        public Task<List<GetDoctorSpecialtyDTO>> GetAllItemsAsync()
        {
            return context.DoctorSpecialties.Include(ds=>ds.Doctors).Include(ds=>ds.Specialties).Select(ds => new GetDoctorSpecialtyDTO
            {
                DoctorId = ds.DoctorId,
                DoctorName=ds.Doctors.FullName,
                SpecialtyId = ds.SpecialtyId,
                SpecialtyName=ds.Specialties.Name
            }).ToListAsync();
        }

        public async Task<(string doctorName, string specialtyName)> GetCreatedItemAscyn(DoctorSpecialties doctorSpecialties)
        {
            var found = await context.DoctorSpecialties.Include(ds=>ds.Doctors).Include(ds=>ds.Specialties).Where(ds =>
            ds.DoctorId == doctorSpecialties.DoctorId &&
            ds.SpecialtyId == doctorSpecialties.SpecialtyId).FirstOrDefaultAsync();
            return (found!.Doctors.FullName, found.Specialties.Name);
            
        }

    }
}
