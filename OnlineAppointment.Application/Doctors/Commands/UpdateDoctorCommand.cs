using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.DTOs;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Doctors.Commands
{
    public class UpdateDoctorCommand:ICommand<Result<DoctorResponseDTO>>
    {
        [JsonIgnore]
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
    }
}
