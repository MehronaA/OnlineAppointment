using OnlineAppointment.Application.Common.Validations;
using OnlineAppointment.Application.DoctorWorkingHour.Command;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorWorkingHour.Validators
{
    public class CreateDoctorWorkingHourValidator : IValidator<CreateDoctorWorkinHourCommand>
    {
        public ValidationResult Validate(CreateDoctorWorkinHourCommand instance)
        {
            var validationResult= new ValidationResult();
            if (instance == null)
                validationResult.AddError("You're requesting nullable command");
            if (instance.DoctorId == Guid.Empty)
                validationResult.AddError("DoctorId is empty");
            if (instance.TimeFrom >= instance.TimeTo)
                validationResult.AddError("Time from cannot be greater than time to");
            if (instance.TimeFrom == TimeOnly.MinValue || instance.TimeFrom == TimeOnly.MinValue
                || instance.TimeTo == TimeOnly.MaxValue || instance.TimeTo == TimeOnly.MinValue)
                validationResult.AddError("Wrong Time");
            if (instance.BreakTimeFrom >= instance.BreakTimeTo)
                validationResult.AddError("Break Time from cannot be greater than time to");
            if (instance.BreakTimeFrom == TimeOnly.MinValue || instance.BreakTimeFrom == TimeOnly.MaxValue
                || instance.BreakTimeTo == TimeOnly.MaxValue || instance.BreakTimeTo== TimeOnly.MinValue)
                validationResult.AddError("Wrong break Time");
            if (instance.SlotMinutes <= 0)
                validationResult.AddError("Minutes cannot be negative or 0");
            if (instance.SlotMinutes > 30)
                validationResult.AddError("Slot minutes cannot be greater than 30 minutes");
            return validationResult;
            
        }
    }
}
