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
            var validationResult = new ValidationResult();

            if (instance.Id == Guid.Empty)
                validationResult.AddError("Invalid id");

            if (instance.Date < DateOnly.FromDateTime(DateTime.Today))
                validationResult.AddError("The date cannot be less than today's.");

            if (instance.Date == DateOnly.MaxValue)
                validationResult.AddError("Invalid date");

            //if (instance.TimeFrom >= instance.TimeTo)
            //    validationResult.AddError("Time from cannot be greater than time to");

            if (instance.TimeFrom == TimeOnly.MinValue || instance.TimeFrom == TimeOnly.MaxValue)
                //|| instance.TimeTo == TimeOnly.MaxValue || instance.TimeTo == TimeOnly.MinValue)
                validationResult.AddError("Wrong Time");
            return validationResult;
        }
    }
}
