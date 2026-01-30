using OnlineAppointment.Application.Specialties.Commands;
using OnlineAppointment.Application.Specialties.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Specialties.Mappers
{
    public static class SpecialtyMapper
    {
        public static SpecialtyResponseDTO ToDTO(this OnlineAppointment.Domain.Entities.Specialties specialties)
        {
            return new SpecialtyResponseDTO
            {
                Id = specialties.Id,
                Name = specialties.Name,
                IsActive = specialties.IsActive,
                CreatedAt = specialties.CreatedAt
            };
        }

        public static OnlineAppointment.Domain.Entities.Specialties ToEntity(this CreateSpecialtyCommand command)
        {
            return new OnlineAppointment.Domain.Entities.Specialties
            {
                Name = command.Name,
                CreatedAt = DateTimeOffset.UtcNow,
                IsActive = true
            };
        }
        public static List<SpecialtyResponseDTO> ToDTO(this List<OnlineAppointment.Domain.Entities.Specialties> specialties) 
        { 
            return specialties.Select(x => ToDTO(x)).ToList();

        }

    }
}
