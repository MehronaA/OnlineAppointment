using OnlineAppointment.Domain.DTOs;
using OnlineAppointment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Domain.Interfaces
{
    public interface IDoctorSpecialtyRepository
    {
        Task<List<GetDoctorSpecialtyDTO>> GetAllItemsAsync();
        Task<bool> ExistAsync(Guid doctorId, int specialtyId);
        Task CreateItemAsync(DoctorSpecialties doctorSpecialties);
        Task<(string doctorName, string specialtyName)> GetCreatedItemAscyn(DoctorSpecialties doctorSpecialties);
        Task DeleteItemAsync(DoctorSpecialties doctorSpecialties);

    }
}
