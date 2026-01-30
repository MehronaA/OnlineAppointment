using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Domain.Entities
{
    public class DoctorWorkingHours
    {
        public Guid Id { get; set; }=Guid.NewGuid();
        public Guid DoctorId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly TimeFrom { get; set; }
        public TimeOnly TimeTo { get; set; }
        public TimeOnly BreakTimeFrom { get; set; }
        public TimeOnly BreakTimeTo { get; set; }
        public int SlotMinutes { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset CreatedAt { get; set; }

        public Doctors Doctors { get; set; } = null!;

    }
}
