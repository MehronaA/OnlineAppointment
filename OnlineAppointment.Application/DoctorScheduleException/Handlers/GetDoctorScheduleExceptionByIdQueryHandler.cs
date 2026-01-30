using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorScheduleException.DTOs;
using OnlineAppointment.Application.DoctorScheduleException.Mappers;
using OnlineAppointment.Application.DoctorScheduleException.Queries;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorScheduleException.Handlers
{
    public class GetDoctorScheduleExceptionByIdQueryHandler(IDoctorScheduleExceptionRepository doctorScheduleExceptionRepository) 
        : IQueryHandler<GetDoctorScheduleExceptionByIdQuery, Result<DoctorScheduleExceptionResponseDTO>>
    {
        public async Task<Result<DoctorScheduleExceptionResponseDTO>> HandleAsync(GetDoctorScheduleExceptionByIdQuery query)
        {
            var dbRequest= await doctorScheduleExceptionRepository.GetItemByIdAsync(query.Id);
            if (dbRequest is null)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Exception not found", ErrorType.NotFound);

            return Result<DoctorScheduleExceptionResponseDTO>.Ok(dbRequest.ToDTO());
        }
    }
}