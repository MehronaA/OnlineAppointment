using OnlineAppointment.Application.Common.Validations;
using OnlineAppointment.Application.Doctors.Commands;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Doctors.Validators
{
    public class UpdateDoctorCommandValidator : IValidator<UpdateDoctorCommand>
    {
        public ValidationResult Validate(UpdateDoctorCommand instance)
        {
            var validationResult = new ValidationResult();
            if (string.IsNullOrWhiteSpace(instance.FullName))
                validationResult.AddError("Doctors full name is required");
            if (instance.FullName.Trim().Length < 4)
                validationResult.AddError("Doctors full name should be longer");
            if (instance.FullName.Trim().Length > 250)
                validationResult.AddError("Doctors full name must be less than 250 characters");
            return validationResult;
        }
    }
}
