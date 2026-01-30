using OnlineAppointment.Application.Common.Validations;
using OnlineAppointment.Application.DoctorScheduleException.Commands;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorScheduleException.Validators
{
    public class UpdateDoctorScheduleExceptionValidator : IValidator<UpdateDoctorScheduleExceptionCommand>
    {
        public ValidationResult Validate(UpdateDoctorScheduleExceptionCommand instance)
        {
            var validationResult = new ValidationResult();

            if (instance == null)
            {
                validationResult.AddError("Command is empty");
                return validationResult;
            }

            if (instance.Id.HasValue && instance.Id.Value == Guid.Empty)
                validationResult.AddError("Id is invalid");

            if (instance.DoctorId.HasValue && instance.DoctorId.Value == Guid.Empty)
                validationResult.AddError("Doctor id is invalid");

            if (instance.Date.HasValue && instance.Date.Value < DateOnly.FromDateTime(DateTime.Today))
                validationResult.AddError("The date cannot be less than today's.");

            if (instance.Type.HasValue && !Enum.IsDefined(typeof(ScheduleExceptionType), instance.Type.Value))
                validationResult.AddError("Type is invalid");

            if (instance.TimeFrom.HasValue ^ instance.TimeTo.HasValue)
                validationResult.AddError("Both TimeFrom and TimeTo must be provided together.");

            if (instance.TimeFrom.HasValue && instance.TimeTo.HasValue)
            {
                if (instance.TimeFrom.Value >= instance.TimeTo.Value)
                    validationResult.AddError("TimeFrom must be less than TimeTo.");
            }

            if (instance.Type == ScheduleExceptionType.Cancelled)
            {
                if (instance.TimeFrom.HasValue || instance.TimeTo.HasValue)
                    validationResult.AddError("For Cancelled type, TimeFrom/TimeTo must be null.");
            }

            if (instance.Type == ScheduleExceptionType.OverrideHours)
            {
                if (!instance.TimeFrom.HasValue || !instance.TimeTo.HasValue)
                    validationResult.AddError("For OverrideHours type, TimeFrom and TimeTo are required.");
            }

            if (!instance.DoctorId.HasValue
                && !instance.Date.HasValue
                && !instance.Type.HasValue
                && !instance.TimeFrom.HasValue
                && !instance.TimeTo.HasValue)
            {
                validationResult.AddError("At least one field must be provided for update.");
            }

            return validationResult;
        }

    }
}
