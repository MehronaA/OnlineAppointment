using OnlineAppointment.Application.DoctorScheduleException.Commands;
using OnlineAppointment.Application.DoctorScheduleException.DTOs;
using OnlineAppointment.Domain.Entities;
using OnlineAppointment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorScheduleException.Mappers
{
    public static class DoctorScheduleExceptionMapper
    {
        public static DoctorScheduleExceptionResponseDTO ToDTO(this DoctorScheduleExceptions doctorScheduleExceptions) 
        {
            return new DoctorScheduleExceptionResponseDTO
            {
                Id = doctorScheduleExceptions.Id,
                DoctorId = doctorScheduleExceptions.DoctorId,
                Date = doctorScheduleExceptions.Date,
                Type = doctorScheduleExceptions.Type,
                TimeFrom = doctorScheduleExceptions.TimeFrom??default,
                TimeTo = doctorScheduleExceptions.TimeTo ??default,
                CreatedAt = doctorScheduleExceptions.CreatedAt
            };
        }

        public static DoctorScheduleExceptions ToEntity(this CreateDoctorScheduleExceptionCommand command)
        {
            return new DoctorScheduleExceptions
            {
                DoctorId = command.DoctorId,
                Date = command.Date,
                Type = command.Type,
                TimeFrom = command.TimeFrom,  
                TimeTo = command.TimeTo,
                CreatedAt = DateTimeOffset.UtcNow
            };
        }
        public static DoctorScheduleExceptions ToEntity(this UpdateDoctorScheduleExceptionCommand command)
        {
            return new DoctorScheduleExceptions
            {
                Id = command.Id,
                DoctorId = command.DoctorId.Value,
                Date = command.Date.Value,
                Type = command.Type.Value ,
                TimeFrom = command.TimeFrom ,
                TimeTo = command.TimeTo
            };
        }
        public static List<DoctorScheduleExceptionResponseDTO> ToDTO(this List<DoctorScheduleExceptions> list)
        {
            return list.Select(x=>ToDTO(x)).ToList();
        }
    }
}
