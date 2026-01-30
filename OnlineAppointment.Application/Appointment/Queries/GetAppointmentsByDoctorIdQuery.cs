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
    public class GetAppointmentsByDoctorIdQuery(Guid id):IQuery<Result<List<AppointmentResponseDTO>>>
    {
        public Guid DoctorId = id;
    }
}
