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
    public class GetDoctorByIdQueryHandler(IDoctorRepository doctorRepository)
        : IQueryHandler<GetDoctorByIdQuery, Result<DoctorResponseDTO>>
    {
        public async Task<Result<DoctorResponseDTO>> HandleAsync(GetDoctorByIdQuery query)
        {
            var itemFromDb= await doctorRepository.GetItemByIdAsync(query.Id);
            if (itemFromDb is null)
                return Result<DoctorResponseDTO>.Fail("Doctor with given id not found", ErrorType.NotFound);

            return Result<DoctorResponseDTO>.Ok(itemFromDb.ToDTO());

        }
    }
}
