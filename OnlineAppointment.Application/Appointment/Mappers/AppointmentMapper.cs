using OnlineAppointment.Application.Appointment.Commands;
using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Appointment.Mappers
{
    public static class AppointmentMapper
    {
        public static Appointments ToEntity(this CreateAppointmentCommand command, int slot)
        {
            return new Appointments
            {
                DoctorId = command.DoctorId,
                FullName = command.FullName,
                PhoneNumber = command.PhoneNumber,
                Date = command.Date,
                TimeFrom = command.TimeFrom,
                TimeTo = command.TimeFrom.AddMinutes(slot),
                Status = Domain.Enums.AppointmentStatus.New,
                CreatedAt=DateTimeOffset.UtcNow
            };
        }
        public static AppointmentResponseDTO ToDTO(this Appointments entity)
        {
            return new AppointmentResponseDTO
            {
                Id = entity.Id,
                DoctorId = entity.DoctorId,
                FullName = entity.FullName,
                PhoneNumber = entity.PhoneNumber,
                Date = entity.Date,
                TimeFrom = entity.TimeFrom,
                TimeTo = entity.TimeTo,
                Status = entity.Status.ToString()
            };
        }

        public static List<AppointmentResponseDTO> ToDTO(this List<Appointments> list) 
        { 
            return list.Select(x => ToDTO(x)).ToList();
        }

        public static Appointments ToEntity(this UpdateAppointmentCommand command, int slot)
        {

            return new Appointments
            {
                Id = command.Id,
                Date = command.Date,
                TimeFrom = command.TimeFrom,
                TimeTo = command.TimeFrom.AddMinutes(slot)
            };
        }
    }
}
