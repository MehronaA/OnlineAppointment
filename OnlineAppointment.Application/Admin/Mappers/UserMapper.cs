using OnlineAppointment.Application.Admin.Commands;
using OnlineAppointment.Application.Admin.DTOs;
using OnlineAppointment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Admin.Mappers
{
    public static class UserMapper
    {
        public static User ToEntity(this CreateUserCommand command, string hash)
        {
            return new User
            {
                PhoneNumber = command.PhoneNumber,
                PasswordHash = hash,
                Status = command.Status,
                DoctorId=command.DoctorId,
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow
            };
        }

        public static UserResponseDTO ToDto(this User user)
        {
            return new UserResponseDTO
            {
                Id=user.Id,
                PhoneNumber = user.PhoneNumber,
                Status = user.Status,
                DoctorId = user.DoctorId,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };
        }
        public static List<UserResponseDTO> ToDto(this List<User> list)
        {
            return list.Select(x => ToDto(x)).ToList();
        }
    }
}
