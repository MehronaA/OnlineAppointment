using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorWorkingHour.DTOs;
using OnlineAppointment.Application.DoctorWorkingHour.Mappers;
using OnlineAppointment.Application.DoctorWorkingHour.Queries;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Formats.Tar;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorWorkingHour.Handlers
{
    public class GetDoctorWorkingHourByIdQueryHandler(IDoctorWorkingHourRepository doctorWorkingHourRepository) : IQueryHandler<GetDoctorWorkingHourByIdQuery, Result<DoctorWorkingHourResponseDTO>>
    {
        public async Task<Result<DoctorWorkingHourResponseDTO>> HandleAsync(GetDoctorWorkingHourByIdQuery query)
        {
            var item= await doctorWorkingHourRepository.GetItemByIdAsync(query.Id);
            if (item is null)
                return Result<DoctorWorkingHourResponseDTO>.Fail("Item not found");

            return Result<DoctorWorkingHourResponseDTO>.Ok(item.ToDto());
        }

    }
}
