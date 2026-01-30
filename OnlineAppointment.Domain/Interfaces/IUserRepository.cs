using OnlineAppointment.Domain.Entities;
using OnlineAppointment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetItemsAsync();
        Task<User?> GetItemByIdAsync(Guid id);
        Task<User?> GetByPhoneNumber(string phone);
        Task<User?> GetUserByDoctorId(Guid id);
        Task CreateItemAsync(User admin);
        Task ChangeItemsStatus(Guid id, bool status);
        Task UpdateItemAsync(Guid id, AdminStatus status);
        Task DeleteItemAsync(User admin);

    }
}
