using OnlineAppointment.Application.Appointment.Commands;
using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Application.Appointment.Mappers;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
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

            var exceptionExists = await doctorScheduleExceptionRepository.CheckDuplicateByDate(itemExist.DoctorId, command.Date);
            if (exceptionExists is not null)
                return Result<AppointmentResponseDTO>.Fail("Doctor is not working", ErrorType.Conflict);

            var workingHour = await doctorWorkingHourRepository.CheckingTheWorkingHourByDate(itemExist.DoctorId, command.Date);
            if (workingHour is null)
                return Result<AppointmentResponseDTO>.Fail("Doctor is not working", ErrorType.Conflict);

            var isOutsideWorkingHours = command.TimeFrom < workingHour.TimeFrom || command.TimeFrom.AddMinutes(workingHour.SlotMinutes) > workingHour.TimeTo;
            if (isOutsideWorkingHours)
                return Result<AppointmentResponseDTO>.Fail("Outside working hours", ErrorType.Conflict);

            var overlapsBreak = command.TimeFrom < workingHour.BreakTimeTo && command.TimeFrom.AddMinutes(workingHour.SlotMinutes) > workingHour.BreakTimeFrom;
            if (overlapsBreak)
                return Result<AppointmentResponseDTO>.Fail("Overlaps break time", ErrorType.NotFound);

            var appointmentConflict = await appointmentRepository.AppointmentConflictAsync(command.ToEntity(workingHour.SlotMinutes));
            if (appointmentConflict)
                return Result<AppointmentResponseDTO>.Fail("Selected time is already booked", ErrorType.Conflict);

            var entity = command.ToEntity(workingHour.SlotMinutes);

            try { 
            await appointmentRepository.UpdateItemAsync(command.ToEntity(workingHour.SlotMinutes));
            await unitOfWork.SaveChanges();
            }
            catch (Exception ex)
            {
                return Result<AppointmentResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }
            return Result<AppointmentResponseDTO>.Ok(entity.ToDTO());
        }
    }
}
