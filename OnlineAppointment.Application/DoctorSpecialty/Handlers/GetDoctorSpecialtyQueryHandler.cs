using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorSpecialty.DTOs;
using OnlineAppointment.Application.DoctorSpecialty.Mappers;
using OnlineAppointment.Application.DoctorSpecialty.Queries;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorSpecialty.Handlers
{
    public class GetDoctorSpecialtyQueryHandler(IDoctorSpecialtyRepository doctorSpecialtyRepository) : IQueryHandler<GetDoctorSpecialtyQuery, Result<List<DoctorSpecialtyResponseDTO>>>
    {
        public async Task<Result<List<DoctorSpecialtyResponseDTO>>> HandleAsync(GetDoctorSpecialtyQuery query)
        {
            var dbRequest=await doctorSpecialtyRepository.GetAllItemsAsync();

            return Result<List<DoctorSpecialtyResponseDTO>>.Ok(dbRequest.ToDTO());
            
        }
    }
}
