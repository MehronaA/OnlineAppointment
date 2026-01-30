using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorScheduleException.DTOs;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorScheduleException.Queries
{
    public class GetDoctorScheduleExceptionByIdQuery(Guid id) : IQuery<Result<DoctorScheduleExceptionResponseDTO>>
    {
        public Guid Id = id;
    }
}
