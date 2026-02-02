using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Application.Appointment.Queries;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Enums;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Appointment.Handlers
{
    public class GetSlotsByDoctorIdAndDateQueryHandler(IDoctorRepository doctorRepository,
        IDoctorWorkingHourRepository doctorWorkingHourRepository,
        IDoctorScheduleExceptionRepository doctorScheduleExceptionRepository
        ) : IQueryHandler<GetSlotsByDoctorIdAndDateQuery, Result<List<SlotResponseDTO>>>
    {
        public async Task<Result<List<SlotResponseDTO>>> HandleAsync(GetSlotsByDoctorIdAndDateQuery query)
        {
            var doctorExist= await doctorRepository.GetActiveItemAsync(query.DoctorId);
            if (doctorExist is null)
                return Result<List<SlotResponseDTO>>.Fail("Doctor doesn't exist or doctor is inactive", ErrorType.Conflict);

            var workingHour= await doctorWorkingHourRepository.GetItemByDayOFWeek(query.DoctorId,query.Date.DayOfWeek);
            if (workingHour is null)
                return Result<List<SlotResponseDTO>>.Fail("Doctor is not working", ErrorType.Conflict);

            var exceptionExist= await doctorScheduleExceptionRepository.GetItemByDoctorId(query.DoctorId,query.Date);
            if (exceptionExist is not null &&  exceptionExist.Type == ScheduleExceptionType.Cancelled)
                return Result<List<SlotResponseDTO>>.Fail("Doctor is not working");

            if (exceptionExist is not null && exceptionExist.Type == ScheduleExceptionType.OverrideHours)
                return Result<List<SlotResponseDTO>>.Ok(GetSlots(exceptionExist.TimeFrom.Value, exceptionExist.TimeTo.Value,workingHour.SlotMinutes));

            return Result<List<SlotResponseDTO>>.Ok(GetSlots(workingHour.TimeFrom, workingHour.TimeTo, workingHour.SlotMinutes));



            
        }


        private static List<SlotResponseDTO> GetSlots(TimeOnly timeFrom, TimeOnly timeTo, int slot)
        { 
            var slots = new List<SlotResponseDTO>();
            for (var i = timeFrom; i < timeTo; i.AddMinutes(slot))
            {
                slots.Add(new SlotResponseDTO() { TimeFrom = i });
            }

            return slots;
        }
    }
}
