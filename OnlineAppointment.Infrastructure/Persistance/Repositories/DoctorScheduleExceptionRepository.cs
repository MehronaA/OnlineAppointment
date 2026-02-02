using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using OnlineAppointment.Domain.Entities;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OnlineAppointment.Infrastructure.Persistance.Repositories
{
    public class DoctorScheduleExceptionRepository(ApplicationDbContext context) : IDoctorScheduleExceptionRepository
    {
        public async Task<DoctorScheduleExceptions?> CheckDuplicateByDate(Guid docotorId,DateOnly date)
        {
            return await context.DoctorScheduleExceptions.
                Where(dse =>dse.DoctorId==docotorId && dse.Date == date).FirstOrDefaultAsync();
        }

        public async Task CreateItemAsync(DoctorScheduleExceptions doctorScheduleExceptions)
        {
            await context.AddAsync(doctorScheduleExceptions);
            return;
        }

        public async Task DeleteItemAsync(Guid id)
        {
            var item = await context.DoctorScheduleExceptions.FindAsync(id);
            context.Remove(item!);
            return;

        }


        public Task<List<DoctorScheduleExceptions>> GetAllItemsAsync()
        {
            return context.DoctorScheduleExceptions.Select(dse => new DoctorScheduleExceptions
            {
                Id = dse.Id,
                DoctorId = dse.DoctorId,
                Date = dse.Date,
                Type = dse.Type,
                TimeFrom = dse.TimeFrom,
                TimeTo = dse.TimeTo,
                CreatedAt = dse.CreatedAt
            }).ToListAsync();
        }

        public async Task<DoctorScheduleExceptions?> GetItemByDoctorId(Guid doctorId, DateOnly date)
        {
            return await context.DoctorScheduleExceptions.FirstOrDefaultAsync(dse => dse.DoctorId == doctorId && dse.Date == date);
        }

        public async Task<DoctorScheduleExceptions?> GetItemByIdAsync(Guid id)
        {
            return await context.DoctorScheduleExceptions.FindAsync(id);
        }

        public async Task UpdateItemAsync(DoctorScheduleExceptions doctorScheduleExceptions)
        {
            var item = await context.DoctorScheduleExceptions.FindAsync(doctorScheduleExceptions.Id);
            if(doctorScheduleExceptions.DoctorId!= Guid.Empty)
                item!.DoctorId = doctorScheduleExceptions.DoctorId;
            if(doctorScheduleExceptions.Date!= default)
                item!.Date = doctorScheduleExceptions.Date;
            if(doctorScheduleExceptions.Type!=default)
                item!.Type = doctorScheduleExceptions.Type;
            if(doctorScheduleExceptions.TimeFrom!=default)
                item!.TimeFrom = doctorScheduleExceptions.TimeFrom;
            if(doctorScheduleExceptions.TimeTo!=default)
                item!.TimeTo = doctorScheduleExceptions.TimeTo;
            return;
            
        }

    }
}
