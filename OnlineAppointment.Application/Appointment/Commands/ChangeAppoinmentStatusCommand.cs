using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Enums;

namespace OnlineAppointment.Application.Appointment.Commands
{
    public class ChangeAppoinmentStatusCommand:ICommand<Result<AppointmentResponseDTO>>
    {
        public Guid Id { get; set; }
        public AppointmentStatus Status { get; set; }
    }
}
