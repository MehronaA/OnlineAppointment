using OnlineAppointment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Domain.Interfaces
{
    public interface IDoctorWorkingHourRepository
    {
        Task<List<DoctorWorkingHours>> GetItemsAsync();
        Task<DoctorWorkingHours?> GetItemByIdAsync(Guid id);
        Task<DoctorWorkingHours?> GetItemByDayOFWeek(Guid doctorId, DayOfWeek day);
        Task<DoctorWorkingHours?> CheckingTheWorkingHourByDate(Guid doctorId, DateOnly date);
        Task CreateItemAsync(DoctorWorkingHours doctorWorkingHours);
        Task ChangeItemsStatusAsync(Guid id, bool status);
        Task UpdateItemAsync(DoctorWorkingHours doctorWorkingHours);
        Task DeleteItemAsync(Guid id);
    }
}
