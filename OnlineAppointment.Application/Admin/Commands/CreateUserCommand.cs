using OnlineAppointment.Application.Admin.DTOs;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Admin.Commands
{
    public class CreateUserCommand:ICommand<Result<UserResponseDTO>>
    {
        public string PhoneNumber { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string ConfirmPassword { get; set; } = null!;
        public AdminStatus Status { get; set; }
        public Guid? DoctorId { get; set; }

    }
}
