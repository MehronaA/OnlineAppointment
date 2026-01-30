using Microsoft.EntityFrameworkCore;
using OnlineAppointment.Application.DoctorWorkingHour.Command;
using OnlineAppointment.Domain.Entities;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace OnlineAppointment.Infrastructure.Persistance.Repositories
{
    public class DoctorWorkingHourRepository(ApplicationDbContext context) : IDoctorWorkingHourRepository
    {
        public async Task ChangeItemsStatusAsync(Guid id, bool status)
        {
            var item = await context.DoctorWorkingHours.FindAsync(id);
            item!.IsActive= status;
            return;
        }

        public async Task<DoctorWorkingHours?> CheckingTheWorkingHourByDate(Guid doctorId, DateOnly date)
        {
            return await context.DoctorWorkingHours.Where(dwh => dwh.DoctorId == doctorId && dwh.DayOfWeek == date.DayOfWeek).FirstOrDefaultAsync();
        }

        public async Task CreateItemAsync(DoctorWorkingHours doctorWorkingHours)
        {
            await context.DoctorWorkingHours.AddAsync(doctorWorkingHours);
            return;
        }


        public async Task DeleteItemAsync(Guid id)
        {
            var item = await context.DoctorWorkingHours.FindAsync(id);
            context.DoctorWorkingHours.Remove(item!);
            await context.SaveChangesAsync();
            return;
        }

        public async Task<DoctorWorkingHours?> GetItemByDayOFWeek(Guid doctorId, DayOfWeek day)
        {
            return await context.DoctorWorkingHours.Where(dwh => dwh.DoctorId == doctorId && dwh.DayOfWeek == day).FirstOrDefaultAsync();
        }

        public async Task<DoctorWorkingHours?> GetItemByIdAsync(Guid id)
        {
            return await context.DoctorWorkingHours.FindAsync(id);
        }

        public async Task<List<DoctorWorkingHours>> GetItemsAsync()
        {
            return await context.DoctorWorkingHours.Select(dwh => new DoctorWorkingHours
            {
                Id = dwh.Id,
                DoctorId = dwh.DoctorId,
                DayOfWeek = dwh.DayOfWeek,
                SlotMinutes = dwh.SlotMinutes,
                TimeFrom = dwh.TimeFrom,
                TimeTo = dwh.TimeTo,
                IsActive = dwh.IsActive,
                CreatedAt = dwh.CreatedAt
            }).ToListAsync();
        }


        public async Task UpdateItemAsync(DoctorWorkingHours doctorWorkingHours)
        {
            var item = await context.DoctorWorkingHours.FindAsync(doctorWorkingHours.Id);
                item!.DoctorId = doctorWorkingHours.DoctorId;

                item.DayOfWeek = doctorWorkingHours.DayOfWeek;

                item.TimeFrom = doctorWorkingHours.TimeFrom;

                item.TimeTo = doctorWorkingHours.TimeTo;

                item.BreakTimeFrom = doctorWorkingHours.BreakTimeFrom;

                item.BreakTimeTo = doctorWorkingHours.BreakTimeTo;

                item.SlotMinutes = doctorWorkingHours.SlotMinutes;
            return;
        }
    }
}
