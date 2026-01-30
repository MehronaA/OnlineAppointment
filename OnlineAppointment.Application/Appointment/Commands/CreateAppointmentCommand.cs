using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Appointment.Commands
{
    public class CreateAppointmentCommand:ICommand<Result<AppointmentResponseDTO>>
    {
        public Guid DoctorId { get; set; }
        public string FullName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public DateOnly Date { get; set; }
        public TimeOnly TimeFrom { get; set; }
    }
}
