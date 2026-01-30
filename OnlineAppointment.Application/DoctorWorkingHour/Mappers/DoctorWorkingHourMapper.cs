using OnlineAppointment.Application.DoctorWorkingHour.Command;
using OnlineAppointment.Application.DoctorWorkingHour.DTOs;
using OnlineAppointment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorWorkingHour.Mappers
{
    public static class DoctorWorkingHourMapper
    {
        public static DoctorWorkingHours ToEntity(this CreateDoctorWorkinHourCommand command) 
        {
            return new DoctorWorkingHours
            {
                Id = Guid.NewGuid(),
                DoctorId = command.DoctorId,
                DayOfWeek = command.DayOfWeek,
                TimeFrom = command.TimeFrom,
                TimeTo = command.TimeTo,
                BreakTimeFrom = command.BreakTimeFrom,
                BreakTimeTo = command.BreakTimeTo,
                SlotMinutes = command.SlotMinutes,
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow
            };
        }
        public static DoctorWorkingHourResponseDTO ToDto(this DoctorWorkingHours entity)
        {
            return new DoctorWorkingHourResponseDTO
            {
                Id = entity.Id,
                DoctorId = entity.DoctorId,
                DayOfWeek = entity.DayOfWeek,
                TimeFrom = entity.TimeFrom,
                TimeTo = entity.TimeTo,
                BreakTimeFrom = entity.BreakTimeFrom,
                BreakTimeTo = entity.BreakTimeTo,
                SlotMinutes = entity.SlotMinutes,
                IsActive = entity.IsActive,
                CreatedAt = entity.CreatedAt
            };
        }
        public static DoctorWorkingHours ToEntity(this UpdateDoctorWorkingHourCommand command)
        {
            return new DoctorWorkingHours
            {
                Id = command.Id,
                DoctorId = command.DoctorId.Value ,
                DayOfWeek = command.DayOfWeek.Value, 
                TimeFrom = command.TimeFrom.Value,
                TimeTo = command.TimeTo.Value,
                BreakTimeFrom = command.BreakTimeFrom.Value,
                BreakTimeTo = command.BreakTimeTo.Value,
                SlotMinutes = command.SlotMinutes.Value,
            };
        }
        public static List<DoctorWorkingHourResponseDTO> ToDTO(this List<DoctorWorkingHours> doctorWorkingHours) 
        { 
            return doctorWorkingHours.Select(dwh=> ToDto(dwh)).ToList();
        }
    }
}
