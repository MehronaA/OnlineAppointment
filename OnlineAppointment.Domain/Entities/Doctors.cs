using OnlineAppointment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Domain.Entities
{
    public class Doctors
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FullName { get; set; } = null!;
        public bool IsActive { get; set; }
        public DateTimeOffset CreatedAt { get; set; }

        public List<Appointments> Appointments { get; set; } = [];
        public List<DoctorScheduleExceptions> DoctorScheduleExceptions { get; set; } = [];
        public List<DoctorWorkingHours> DoctorWorkingHours { get; set; } = [];
        public List<DoctorSpecialties> DoctorSpecialties { get; set; } = [];
        public User? User { get; set; }
    }
}
