using OnlineAppointment.Application.DoctorSpecialty.Commands;
using OnlineAppointment.Application.DoctorSpecialty.DTOs;
using OnlineAppointment.Domain.DTOs;
using OnlineAppointment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorSpecialty.Mappers
{
    public static class DoctorSpecialtyMapper
    {
        public static DoctorSpecialties ToEntity(this CreateDoctorSpecialtyCommand doctorSpecialtyCommand)
        {
            return new DoctorSpecialties
            {
                DoctorId = doctorSpecialtyCommand.DoctorId,
                SpecialtyId = doctorSpecialtyCommand.SpecialtyId
            };
        }
        public static DoctorSpecialties ToEntity(this DeleteDoctorSpecialtyCommand deleteDoctorSpecialtyCommand) 
        {
            return new DoctorSpecialties
            {
                DoctorId = deleteDoctorSpecialtyCommand.DoctorId,
                SpecialtyId = deleteDoctorSpecialtyCommand.SpecialtyId
            };
        }

        public static DoctorSpecialtyResponseDTO ToDto(this CreateDoctorSpecialtyCommand command, string doctorName, string specialtyName)
        {
            return new DoctorSpecialtyResponseDTO
            {
                DoctorId = command.DoctorId,
                DoctorName = doctorName,
                SpecialtyId = command.SpecialtyId,
                SpecialtyName = specialtyName
            };
        }
        public static List<DoctorSpecialtyResponseDTO> ToDTO(this List<GetDoctorSpecialtyDTO> getDoctorSpecialtyDTO)
        { 
            return getDoctorSpecialtyDTO.Select(ds=>new DoctorSpecialtyResponseDTO
            {
                DoctorId = ds.DoctorId,
                DoctorName = ds.DoctorName,
                SpecialtyId = ds.SpecialtyId,
                SpecialtyName = ds.SpecialtyName
            }).ToList();
        }
    }

}
