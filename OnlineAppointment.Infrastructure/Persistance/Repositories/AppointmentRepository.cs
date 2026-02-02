using Microsoft.EntityFrameworkCore;
using OnlineAppointment.Domain.Entities;
using OnlineAppointment.Domain.Enums;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace OnlineAppointment.Infrastructure.Persistance.Repositories
{
    public class AppointmentRepository(ApplicationDbContext context) : IAppointmentRepository
    {
        public async Task<bool> AppointmentConflictAsync(Appointments appointments, Guid? excludeAppointmentId = null)
        {
            var hasConflict = await context.Appointments
                .AsNoTracking()
                .AnyAsync(a =>
                    a.DoctorId == appointments.DoctorId &&
                    a.Date == appointments.Date &&
                    a.Status != AppointmentStatus.Cancelled &&
            (excludeAppointmentId == null || a.Id != excludeAppointmentId)&&
                    appointments.TimeFrom < a.TimeTo &&
                    appointments.TimeTo > a.TimeFrom );
            return hasConflict;
        }

        public async Task ChangeItemStatus(Guid id, AppointmentStatus status)
        {
            var item= await context.Appointments.FindAsync(id);
            item!.Status=status;
            return;
        }

        public async Task CreateItemAsync(Appointments appointment)
        {
            await context.Appointments.AddAsync(appointment);
            return;
        }

        public Task DeleteItemAsync(Appointments appointment)
        {
            context.Remove(appointment);
            return Task.CompletedTask;
        }

        public async Task<List<Appointments>> GetItemByDoctorIdAsync(Guid doctorId)
        {
            return await context.Appointments.Where(x => x.DoctorId == doctorId).ToListAsync();
        }

        public async Task<Appointments?> GetItemByIdAsync(Guid id)
        {
            return await context.Appointments.FindAsync(id);
        }

        public async Task<List<Appointments>> GetItemsAsync()
        {
            return await context.Appointments.Select(ap => new Appointments
            {
                Id = ap.Id,
                DoctorId = ap.DoctorId,
                FullName = ap.FullName,
                PhoneNumber = ap.PhoneNumber,
                Date = ap.Date,
                Status = ap.Status,
                TimeTo = ap.TimeTo,
                TimeFrom = ap.TimeFrom
            }).ToListAsync();
        }

        public async Task UpdateItemAsync(Appointments appointment)
        {
            var item = await context.Appointments.FindAsync(appointment.Id);
            item.Date = appointment.Date;
            item.TimeFrom = appointment.TimeFrom;
            item.TimeTo = appointment.TimeTo;
            context.Update(item);
            return;
        }
    }
}
