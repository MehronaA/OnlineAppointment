using OnlineAppointment.Application.Admin.DTOs;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Admin.Queries
{
    public class GetUserByIdQuery(Guid id):IQuery<Result<UserResponseDTO>>
    {
        public Guid Id = id;
    }
}
