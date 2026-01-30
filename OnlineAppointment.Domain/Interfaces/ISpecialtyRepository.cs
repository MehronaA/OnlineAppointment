using OnlineAppointment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Domain.Interfaces
{
    public interface ISpecialtyRepository
    {
        Task<List<Specialties>> GetAllItemsAsync();
        Task<Specialties?> GetItemByIdAsync(int id);
        Task<Specialties?> GetItemByNameAsync(string name);
        Task CreateItemAsync(Specialties specialties);
        Task UpdateItemAsync(int id, string name);
        Task ChangeStatusAsync(int id, bool status);
        Task DeleteItemAsync(Specialties specialties);
    }
}
