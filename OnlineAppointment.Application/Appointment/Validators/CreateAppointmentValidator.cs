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
    public class CreateAppointmentValidator : IValidator<CreateAppointmentCommand>
    {
        public ValidationResult Validate(CreateAppointmentCommand instance)
        {
            var validationResult= new ValidationResult();

            if (instance.DoctorId == Guid.Empty)
                validationResult.AddError("Doctor id is required");

            if (string.IsNullOrWhiteSpace(instance.FullName))
                validationResult.AddError("Full name is required");

            if (instance.FullName.Trim().Length < 5)
                validationResult.AddError("Full name must be longer");

            if (instance.FullName.Trim().Length > 250)
                validationResult.AddError("Full name is too long");

            if (string.IsNullOrWhiteSpace(instance.PhoneNumber))
                validationResult.AddError("Phone number is required");

            if (instance.PhoneNumber.Trim().Length < 7)
                validationResult.AddError("Invalid phone number");

            if (instance.PhoneNumber.Trim().Length > 30)
                validationResult.AddError("Invalid phone number");

            if (instance.Date < DateOnly.FromDateTime(DateTime.Today))
                validationResult.AddError("The date cannot be less than today's.");

            if (instance.Date == DateOnly.MaxValue)
                validationResult.AddError("Invalid date");

            //if (instance.TimeFrom >= instance.TimeTo)
            //    validationResult.AddError("Time from cannot be greater than time to");

            if (instance.TimeFrom == TimeOnly.MinValue || instance.TimeFrom == TimeOnly.MaxValue)
               // || instance.TimeTo == TimeOnly.MaxValue || instance.TimeTo == TimeOnly.MinValue)
                validationResult.AddError("Wrong Time");
            return validationResult;
        }
    }
}
