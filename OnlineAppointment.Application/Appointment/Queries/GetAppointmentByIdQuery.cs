using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Appointment.Queries
{
    public class GetAppointmentByIdQuery(Guid id):IQuery<Result<AppointmentResponseDTO>>
    {
        public Guid Id  = id;
    }
}
