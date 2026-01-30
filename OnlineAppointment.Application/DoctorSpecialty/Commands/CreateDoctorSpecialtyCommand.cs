using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorSpecialty.DTOs;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace OnlineAppointment.Application.DoctorSpecialty.Commands
{
    public class CreateDoctorSpecialtyCommand:ICommand<Result<DoctorSpecialtyResponseDTO>>
    {
        public Guid DoctorId { get; set; }
        public int SpecialtyId { get; set; }
    }
}
