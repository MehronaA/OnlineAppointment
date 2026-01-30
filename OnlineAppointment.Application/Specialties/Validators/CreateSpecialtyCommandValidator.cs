using OnlineAppointment.Application.Common.Validations;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Application.Specialties.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Specialties.Validators
{
    public class CreateSpecialtyCommandValidator : IValidator<CreateSpecialtyCommand>
    {
        public ValidationResult Validate(CreateSpecialtyCommand instance)
        {
            var validationResult = new ValidationResult();
            if (string.IsNullOrWhiteSpace(instance.Name))
                validationResult.AddError("Specialty name is required");
            if (instance.Name.Trim().Length < 5)
                validationResult.AddError("Specialty name must be longer");
            if (instance.Name.Trim().Length > 150)
                validationResult.AddError("Specialty name must be less than 150 characters");
            return validationResult;

                
        }
    }
}
