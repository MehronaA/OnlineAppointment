using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorScheduleException.DTOs;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorScheduleException.Commands
{
    public class DeleteDoctorScheduleExceptionCommand(Guid id):ICommand<Result<string>>
    {
        [JsonIgnore]
        public Guid Id = id;
    }
}
