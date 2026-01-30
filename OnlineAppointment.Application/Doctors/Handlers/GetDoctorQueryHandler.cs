using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.DTOs;
using OnlineAppointment.Application.Doctors.Mappers;
using OnlineAppointment.Application.Doctors.Queries;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Doctors.Handlers
{
    public class GetDoctorQueryHandler(IDoctorRepository doctorRepository)
        : IQueryHandler<GetDoctorQuery, Result<List<DoctorResponseDTO>>>
    {
        public async Task<Result<List<DoctorResponseDTO>>> HandleAsync(GetDoctorQuery query)
        {
            var itemsFromDb = await doctorRepository.GetItemsAsync();

            return Result<List<DoctorResponseDTO>>.Ok(itemsFromDb.ToDto());
        }
    }
}
