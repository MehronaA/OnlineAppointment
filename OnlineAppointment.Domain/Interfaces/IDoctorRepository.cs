using OnlineAppointment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Domain.Interfaces
{
    public interface IDoctorRepository
    {
        Task<List<Doctors>> GetItemsAsync();
        Task<Doctors?> GetItemByIdAsync(Guid id);
        Task<Doctors?> GetActiveItemAsync(Guid id);
        Task<List<Doctors>> GetActiveItemsAsync();
        Task<List<Doctors>> GetItemBySpecialty(int id);
        Task CreateItemAsync(Doctors doctor);
        Task UpdateItemAsync(Guid id,string name);
        Task ChangeStatus(Guid id, bool status);
        Task DeleteItemAsync(Doctors doctor);
    }
}
