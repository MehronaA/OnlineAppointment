using OnlineAppointment.Application.Admin.Commands;
using OnlineAppointment.Application.Common.Validations;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Admin.Validators
{
    public class UpdateUserValidator : IValidator<UpdateUserCommand>
    {
        public ValidationResult Validate(UpdateUserCommand instance)
        {
            var validationResult = new ValidationResult();
            if (instance.Id == Guid.Empty)
                validationResult.AddError("Invalid id");
            if (string.IsNullOrWhiteSpace(instance.Status.ToString()))
                validationResult.AddError("Invalid status");
            if (instance.Status != AdminStatus.Doctor || instance.Status != AdminStatus.Admin || instance.Status != AdminStatus.SuperAdmin)
                validationResult.AddError("Invalid status");
                return validationResult;
        }
    }
}
