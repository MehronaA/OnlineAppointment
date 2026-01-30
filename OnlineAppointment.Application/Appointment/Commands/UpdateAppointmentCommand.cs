using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace OnlineAppointment.Application.Appointment.Commands
{
    public class UpdateAppointmentCommand:ICommand<Result<AppointmentResponseDTO>>
    {
        public Guid Id { get; set; } 
        public DateOnly Date { get; set; }
        public TimeOnly TimeFrom { get; set; }

    }
}
