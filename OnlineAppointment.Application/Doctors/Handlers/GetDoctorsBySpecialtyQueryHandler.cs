using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.DTOs;
using OnlineAppointment.Application.Doctors.Mappers;
using OnlineAppointment.Application.Doctors.Queries;
using OnlineAppointment.Application.DoctorSpecialty.DTOs;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Doctors.Handlers
{
    public class GetDoctorsBySpecialtyQueryHandler(IDoctorRepository doctorRepository) 
        : IQueryHandler<GetDoctorsBySpecialtyQuery, Result<List<DoctorResponseDTO>>>
    {
        public async Task<Result<List<DoctorResponseDTO>>> HandleAsync(GetDoctorsBySpecialtyQuery query)
        {
            var dbRequest = await doctorRepository.GetItemBySpecialty(query.Id);

            return Result<List<DoctorResponseDTO>>.Ok(dbRequest.ToDto());
        }
    }
}
