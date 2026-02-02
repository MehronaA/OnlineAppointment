using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace OnlineAppointment.Application.Appointment.Queries
{
    public class GetSlotsByDoctorIdAndDateQuery:IQuery<Result<List<SlotResponseDTO>>>
    {
        public Guid DoctorId { get; set; }
        public DateOnly Date { get; set; }
    }
}
