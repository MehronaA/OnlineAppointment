using OnlineAppointment.Application.Admin.Commands;
using OnlineAppointment.Application.Admin.DTOs;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Common.Validations;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace OnlineAppointment.Application.Admin.Validators
{
    public class CreateUserValidator : IValidator<CreateUserCommand>
    {
        public ValidationResult Validate(CreateUserCommand instance)
        {
            var validationResult = new ValidationResult();

            if (instance == null)
            {
                validationResult.AddError("Command is empty");
                return validationResult;

            }
            if (string.IsNullOrWhiteSpace(instance.PhoneNumber))
                validationResult.AddError("Phone number is required");
            if (string.IsNullOrWhiteSpace(instance.Password))
                validationResult.AddError("Password is required");
            if (string.IsNullOrWhiteSpace(instance.ConfirmPassword))
                validationResult.AddError("Confirm password is required");

            if (instance.PhoneNumber.Trim().Length < 7 || instance.PhoneNumber.Trim().Length > 30)
                validationResult.AddError("Invalid phone number");

            if (instance.Password != instance.ConfirmPassword)
                validationResult.AddError("Password doesnt match");

            if (instance.Password.Trim().Length < 8)
                validationResult.AddError("Password should have at least 8 characters");

            if (instance.Password.Trim().Length > 40)
                validationResult.AddError("Password should be less than 30 characters");

            if (string.IsNullOrWhiteSpace(instance.Status.ToString()))
                validationResult.AddError("Invalid status");

            return validationResult;
        }
    }
}
