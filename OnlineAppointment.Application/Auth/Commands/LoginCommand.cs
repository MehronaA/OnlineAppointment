using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Auth.Commands
{
    public class LoginCommand:ICommand<Result<string>>
    {
        public string PhoneNumber { get; set; } = null!;
        public string Password { get; set; } = null!;

    }
}
