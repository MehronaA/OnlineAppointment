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
    public class UpdateDoctorWorkingHourValidator : IValidator<UpdateDoctorWorkingHourCommand>
    {
        public ValidationResult Validate(UpdateDoctorWorkingHourCommand instance)
        {
            var result = new ValidationResult();

            if (instance is null)
                result.AddError("DoctorWorkingHours is null");

            if (instance.Id == Guid.Empty)
                result.AddError("Id is empty");

            if (instance.DoctorId == Guid.Empty)
                result.AddError("DoctorId is empty");

            if (!Enum.IsDefined(typeof(DayOfWeek), instance.DayOfWeek))
                result.AddError("Invalid DayOfWeek");

            if (instance.TimeFrom >= instance.TimeTo)
                result.AddError("TimeFrom must be less than TimeTo");

            if (instance.BreakTimeFrom >= instance.BreakTimeTo)
                result.AddError("BreakTimeFrom must be less than BreakTimeTo");

            if (instance.BreakTimeFrom < instance.TimeFrom ||
                instance.BreakTimeTo > instance.TimeTo)
                result.AddError("Break time must be inside working hours");

            if (instance.SlotMinutes <= 0)
                result.AddError("SlotMinutes must be greater than 0");

            if (instance.SlotMinutes > 60)
                result.AddError("SlotMinutes cannot be greater than 60");

            return result;
        }
    }
}
