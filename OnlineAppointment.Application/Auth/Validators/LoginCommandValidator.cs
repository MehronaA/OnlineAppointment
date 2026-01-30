using OnlineAppointment.Application.Auth.Commands;
using OnlineAppointment.Application.Common.Validations;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Auth.Validators
{
    public class LoginCommandValidator : IValidator<LoginCommand>
    {
        public ValidationResult Validate(LoginCommand instance)
        {
            var validationResult= new ValidationResult();
            if (instance.PhoneNumber.Trim().Length > 30 || instance.PhoneNumber.Trim().Length < 9)
                validationResult.AddError("Invalid phone number");
            if (instance.Password.Trim().Length < 8)
                validationResult.AddError("Password should have at least 8 characters");
            if (instance.Password.Trim().Length > 40)
                validationResult.AddError("Password should be less than 30 characters");
            return validationResult;
        }
    }
}
