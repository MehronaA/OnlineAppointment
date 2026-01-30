using OnlineAppointment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorScheduleException.DTOs
{
    public class DoctorScheduleExceptionResponseDTO
    {
        public Guid Id { get; set; } 
        public Guid DoctorId { get; set; }
        public DateOnly Date { get; set; }
        public ScheduleExceptionType Type { get; set; }
        public TimeOnly TimeFrom { get; set; }
        public TimeOnly TimeTo { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
