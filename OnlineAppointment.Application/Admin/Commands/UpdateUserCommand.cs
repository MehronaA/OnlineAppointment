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
    public class UpdateUserCommand:ICommand<Result<UserResponseDTO>>
    {
        public Guid Id { get; set; }
        public AdminStatus Status { get; set; }
    }
}
