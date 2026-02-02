using OnlineAppointment.Domain.Entities;
using OnlineAppointment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Domain.Interfaces
{
    public interface IAppointmentRepository
    {
        Task<List<Appointments>> GetItemsAsync();
        Task<Appointments?> GetItemByIdAsync(Guid id);
        Task<List<Appointments>> GetItemByDoctorIdAsync(Guid doctorId);
        Task CreateItemAsync(Appointments appointment);
        Task<bool> AppointmentConflictAsync(Appointments appointments, Guid? excludeAppointmentId = null);
        Task ChangeItemStatus(Guid id, AppointmentStatus status);
        Task UpdateItemAsync(Appointments appointment);
        Task DeleteItemAsync(Appointments appointment);

    }
}
