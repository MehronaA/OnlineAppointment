using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorWorkingHour.DTOs;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorWorkingHour.Command
{
    public class ChangeDoctorWorkingHourStatusCommand:ICommand<Result<DoctorWorkingHourResponseDTO>>
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }

    }
}
