using OnlineAppointment.Application.Appointment.Commands;
using OnlineAppointment.Application.Common.Validations;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Appointment.Validators
{
    public class UpdateAppointmentValidator : IValidator<UpdateAppointmentCommand>
    {
        public ValidationResult Validate(UpdateAppointmentCommand instance)
        {
            var result = new ValidationResult();

            if (instance.Id == Guid.Empty)
                result.AddError("Invalid id");

            var today = DateOnly.FromDateTime(DateTime.Now);

            if (instance.Date < today)
                result.AddError("The date cannot be in the past.");

            if (instance.Date == DateOnly.MaxValue)
                result.AddError("Invalid date");

            if (instance.TimeFrom == TimeOnly.MinValue || instance.TimeFrom == TimeOnly.MaxValue)
                result.AddError("Wrong time.");

            if (instance.Date == today)
            {
                var nowTime = TimeOnly.FromDateTime(DateTime.Now);

                if (instance.TimeFrom <= nowTime)
                    result.AddError("You cannot set appointment time in the past (time already passed).");
            }

            return result;
        }
    }
}
