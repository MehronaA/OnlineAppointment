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
            var result = new ValidationResult();

            if (instance.DoctorId == Guid.Empty)
                result.AddError("Doctor id is required");

            if (string.IsNullOrWhiteSpace(instance.FullName))
            {
                result.AddError("Full name is required");
            }
            else
            {
                var fullName = instance.FullName.Trim();
                if (fullName.Length < 5)
                    result.AddError("Full name must be at least 5 characters");
                if (fullName.Length > 250)
                    result.AddError("Full name is too long (max 250 characters)");
            }

            if (string.IsNullOrWhiteSpace(instance.PhoneNumber))
            {
                result.AddError("Phone number is required");
            }
            else
            {
                var phone = instance.PhoneNumber.Trim();
                if (phone.Length < 7 || phone.Length > 30)
                    result.AddError("Invalid phone number length");
            }

            var today = DateOnly.FromDateTime(DateTime.Now); 
            if (instance.Date < today)
                result.AddError("The date cannot be in the past.");

            if (instance.TimeFrom == TimeOnly.MinValue || instance.TimeFrom == TimeOnly.MaxValue)
                result.AddError("Wrong time.");

            if (instance.Date == today)
            {
                var nowTime = TimeOnly.FromDateTime(DateTime.Now);

                if (instance.TimeFrom <= nowTime)
                    result.AddError("You cannot book an appointment in the past (time already passed).");
            }

            return result;
        }
    }
}
