using OnlineAppointment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Domain.Interfaces
{
    public interface IDoctorScheduleExceptionRepository
    {
        Task<List<DoctorScheduleExceptions>> GetAllItemsAsync();
        Task<DoctorScheduleExceptions?> GetItemByIdAsync(Guid id);
        Task<DoctorScheduleExceptions?> GetItemByDoctorId(Guid doctorId,DateOnly date);
        Task<DoctorScheduleExceptions?> CheckDuplicateByDate(Guid doctorId ,DateOnly date);
        Task CreateItemAsync(DoctorScheduleExceptions doctorScheduleExceptions);
        Task UpdateItemAsync(DoctorScheduleExceptions doctorScheduleExceptions);
        Task DeleteItemAsync(Guid id);
    }
}
