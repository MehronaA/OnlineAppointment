using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Admin.Commands
{
    public class DeleteUserCommand(Guid id):ICommand<Result<string>>
    {
        public Guid Id = id;
    }
}
