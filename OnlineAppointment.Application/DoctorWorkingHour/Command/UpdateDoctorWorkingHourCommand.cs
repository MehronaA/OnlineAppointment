using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorWorkingHour.DTOs;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Input;

namespace OnlineAppointment.Application.DoctorWorkingHour.Command
{
    public class UpdateDoctorWorkingHourCommand:ICommand<Result<DoctorWorkingHourResponseDTO>>
    {
        [JsonIgnore]
        public Guid Id { get; set; }
        public Guid? DoctorId { get; set; }
        public DayOfWeek? DayOfWeek { get; set; }
        public TimeOnly? TimeFrom { get; set; }
        public TimeOnly? TimeTo { get; set; }
        public TimeOnly? BreakTimeFrom { get; set; }
        public TimeOnly? BreakTimeTo { get; set; }
        public int? SlotMinutes { get; set; }
    }
}
