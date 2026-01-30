using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorWorkingHour.Command;
using OnlineAppointment.Application.DoctorWorkingHour.DTOs;
using OnlineAppointment.Application.DoctorWorkingHour.Mappers;
using OnlineAppointment.Application.DoctorWorkingHour.Queries;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorWorkingHour.Handlers
{
    public class GetDoctorWorkingHourQueryHandler(IDoctorWorkingHourRepository doctorWorkingHourRepository) 
        : IQueryHandler<GetDoctorWorkingHourQuery, Result<List<DoctorWorkingHourResponseDTO>>>
    {
        public async Task<Result<List<DoctorWorkingHourResponseDTO>>> HandleAsync(GetDoctorWorkingHourQuery query)
        {
            var dbReqeust = await doctorWorkingHourRepository.GetItemsAsync();

            return Result<List<DoctorWorkingHourResponseDTO>>.Ok(dbReqeust.ToDTO());

        }
    }
}
