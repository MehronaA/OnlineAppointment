using OnlineAppointment.Application.Appointment.Commands;
using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Application.Appointment.Mappers;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorScheduleException.DTOs;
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
    public class CreateAppointmentCommandHandler(IAppointmentRepository appointmentRepository,
        IDoctorScheduleExceptionRepository doctorScheduleExceptionRepository,
        IDoctorWorkingHourRepository doctorWorkingHourRepository,
        IDoctorRepository doctorRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateAppointmentCommand> validator) : ICommandHandler<CreateAppointmentCommand, Result<AppointmentResponseDTO>>
    { 
        public async Task<Result<AppointmentResponseDTO>> HandleAsync(CreateAppointmentCommand command)
        {
            var validationResult = validator.Validate(command);
            if (!validationResult.IsValid)
                return Result<AppointmentResponseDTO>.Fail(string.Join("; ", validationResult.Errors.Select(e => e)), ErrorType.Validation);
            

            var doctorExists = await doctorRepository.GetActiveItemAsync(command.DoctorId);
            if (doctorExists is null)
                return Result<AppointmentResponseDTO>.Fail("Doctor not found or inactive", ErrorType.NotFound);

            var workingHour = await doctorWorkingHourRepository.CheckingTheWorkingHourByDate(command.DoctorId, command.Date);
            if (workingHour is null)
                return Result<AppointmentResponseDTO>.Fail("Doctor is not working", ErrorType.Conflict);

            var exception = await doctorScheduleExceptionRepository.CheckDuplicateByDate(command.DoctorId, command.Date);

            var dayStart = workingHour.TimeFrom;
            var dayEnd = workingHour.TimeTo;

            if (exception is not null)
            {
                if (exception.Type == ScheduleExceptionType.Cancelled)
                    return Result<AppointmentResponseDTO>.Fail("Doctor is not working", ErrorType.Conflict);

                if (exception.Type == ScheduleExceptionType.OverrideHours)
                {
                    if (!exception.TimeFrom.HasValue || !exception.TimeTo.HasValue)
                        return Result<AppointmentResponseDTO>.Fail("Invalid schedule exception", ErrorType.Internal);

                    dayStart = exception.TimeFrom.Value;
                    dayEnd = exception.TimeTo.Value;
                }
            }

            var appointmentEnd = command.TimeFrom.AddMinutes(workingHour.SlotMinutes);

            var isOutsideWorkingHours =
                command.TimeFrom < dayStart ||
                appointmentEnd > dayEnd;

            if (isOutsideWorkingHours)
                return Result<AppointmentResponseDTO>.Fail("Outside working hours", ErrorType.Conflict);

            if (exception is null || exception.Type != ScheduleExceptionType.OverrideHours)
            {
                var overlapsBreak =
                    command.TimeFrom < workingHour.BreakTimeTo &&
                    appointmentEnd > workingHour.BreakTimeFrom;

                if (overlapsBreak)
                    return Result<AppointmentResponseDTO>.Fail("Overlaps break time", ErrorType.Conflict);
            }

            var entity = command.ToEntity(workingHour.SlotMinutes);

            var hasConflict = await appointmentRepository.AppointmentConflictAsync(entity);
            if (hasConflict)
                return Result<AppointmentResponseDTO>.Fail("Selected time is already booked", ErrorType.Conflict);

            try
            {
                await appointmentRepository.CreateItemAsync(entity);
                await unitOfWork.SaveChanges();
                return Result<AppointmentResponseDTO>.Ok(entity.ToDTO());

            }
            catch
            {
                return Result<AppointmentResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }


        }
    }
}
