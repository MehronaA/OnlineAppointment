using OnlineAppointment.Application.Common.Results;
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
    public class DeleteDoctorWorkingHourCommand(Guid id):ICommand<Result<string>>
    {
        [JsonIgnore]
        public Guid Id = id;
    }
}
