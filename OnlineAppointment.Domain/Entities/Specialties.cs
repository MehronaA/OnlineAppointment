using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Domain.Entities
{
    public class Specialties
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
        public DateTimeOffset CreatedAt { get; set; }

        public List<DoctorSpecialties> DoctorSpecialties { get; set; } = [];
    }
}
