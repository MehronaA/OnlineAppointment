using OnlineAppointment.Application.Appointment.Commands;
using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Application.Appointment.Mappers;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Enums;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Appointment.Handlers
{
    public class UpdateAppointmentCommandHandler(IAppointmentRepository appointmentRepository,
        IDoctorScheduleExceptionRepository doctorScheduleExceptionRepository,
        IDoctorWorkingHourRepository doctorWorkingHourRepository,
        IValidator<UpdateAppointmentCommand> validator,IUnitOfWork unitOfWork) 
        : ICommandHandler<UpdateAppointmentCommand, Result<AppointmentResponseDTO>>
    {
        public async Task<Result<AppointmentResponseDTO>> HandleAsync(UpdateAppointmentCommand command)
        {
            var validationResult = validator.Validate(command);
            if (!validationResult.IsValid)
                return Result<AppointmentResponseDTO>.Fail(string.Join("; ", validationResult.Errors.Select(e => e)), ErrorType.Validation);

            var itemExist = await appointmentRepository.GetItemByIdAsync(command.Id);
            if (itemExist is null)
                return Result<AppointmentResponseDTO>.Fail("Appointment not found", ErrorType.NotFound);

            var workingHour = await doctorWorkingHourRepository.CheckingTheWorkingHourByDate(itemExist.DoctorId, command.Date);
            if (workingHour is null)
                return Result<AppointmentResponseDTO>.Fail("Doctor is not working", ErrorType.Conflict);

            var exceptionExists = await doctorScheduleExceptionRepository.CheckDuplicateByDate(itemExist.DoctorId, command.Date);

            var dayStart = workingHour.TimeFrom;
            var dayEnd = workingHour.TimeTo;

            if (exceptionExists is not null)
            {
                if (exceptionExists.Type == ScheduleExceptionType.Cancelled)
                    return Result<AppointmentResponseDTO>.Fail("Doctor is not working", ErrorType.Conflict);

                if (exceptionExists.Type == ScheduleExceptionType.OverrideHours)
                {
                    dayStart = exceptionExists.TimeFrom.Value;
                    dayEnd = exceptionExists.TimeTo.Value;
                }
            }

            var appointmentEnd = command.TimeFrom.AddMinutes(workingHour.SlotMinutes);

            var isOutsideWorkingHours = command.TimeFrom < workingHour.TimeFrom;
            if (isOutsideWorkingHours)
                return Result<AppointmentResponseDTO>.Fail("Outside working hours", ErrorType.Conflict);

            if (exceptionExists is null || exceptionExists.Type != ScheduleExceptionType.OverrideHours)
            {
                var overlapsBreak = command.TimeFrom < workingHour.BreakTimeTo && appointmentEnd > workingHour.BreakTimeFrom;
                if (overlapsBreak)
                    return Result<AppointmentResponseDTO>.Fail("Overlaps break time", ErrorType.Conflict);
            }


            var appointmentConflict = await appointmentRepository.AppointmentConflictAsync(command.ToEntity(workingHour.SlotMinutes),command.Id);
            if (appointmentConflict)
                return Result<AppointmentResponseDTO>.Fail("Selected time is already booked", ErrorType.Conflict);

            var entity = command.ToEntity(workingHour.SlotMinutes);

            try { 
            await appointmentRepository.UpdateItemAsync(entity);
            await unitOfWork.SaveChanges();
            return Result<AppointmentResponseDTO>.Ok(entity.ToDTO());

            }
            catch (Exception ex)
            {
                return Result<AppointmentResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }
        }
    }
}
