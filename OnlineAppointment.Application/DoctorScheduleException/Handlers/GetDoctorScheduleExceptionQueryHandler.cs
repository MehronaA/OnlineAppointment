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
    public class GetDoctorScheduleExceptionQueryHandler(IDoctorScheduleExceptionRepository doctorScheduleExceptionRepository) 
        : IQueryHandler<GetDoctorScheduleExceptionQuery, Result<List<DoctorScheduleExceptionResponseDTO>>>
    {
        public async Task<Result<List<DoctorScheduleExceptionResponseDTO>>> HandleAsync(GetDoctorScheduleExceptionQuery query)
        {
            var dbRequest= await doctorScheduleExceptionRepository.GetAllItemsAsync();

            return Result<List<DoctorScheduleExceptionResponseDTO>>.Ok(dbRequest.ToDTO());
        }
    }
}
