using OnlineAppointment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Admin.DTOs
{
    public class UserResponseDTO
    {
        public Guid Id { get; set; } 
        public string PhoneNumber { get; set; } = null!;
        public AdminStatus Status { get; set; }
        public Guid? DoctorId { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
