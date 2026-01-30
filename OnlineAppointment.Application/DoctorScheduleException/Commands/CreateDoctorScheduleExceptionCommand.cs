using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorScheduleException.DTOs;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorScheduleException.Commands
{
    public class CreateDoctorScheduleExceptionCommand:ICommand<Result<DoctorScheduleExceptionResponseDTO>>
    {
        public Guid DoctorId { get; set; }
        public DateOnly Date { get; set; }
        public ScheduleExceptionType Type { get; set; }
        public TimeOnly? TimeFrom { get; set; }
        public TimeOnly? TimeTo { get; set; }
    }
}
