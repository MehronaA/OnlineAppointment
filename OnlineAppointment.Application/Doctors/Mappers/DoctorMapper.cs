using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using OnlineAppointment.Application.Doctors.Commands;
using OnlineAppointment.Application.Doctors.DTOs;
using OnlineAppointment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Doctors.Mappers
{
    public static class DoctorMapper
    {
        public static DoctorResponseDTO ToDTO(this OnlineAppointment.Domain.Entities.Doctors doctors)
        {
            return new DoctorResponseDTO
            {
                Id = doctors.Id,
                FullName = doctors.FullName,
                IsActive = doctors.IsActive,
                CreatedAt = doctors.CreatedAt,
            };
        }
        public static OnlineAppointment.Domain.Entities.Doctors ToEntity(this CreateDoctorCommand command)
        {
            return new OnlineAppointment.Domain.Entities.Doctors
            {
                FullName = command.FullName,
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow
            };
        }
        public static List<DoctorResponseDTO> ToDto(this List<OnlineAppointment.Domain.Entities.Doctors> doctors)
        {
            return doctors.Select(x => ToDTO(x)).ToList();
        }
    }
}
