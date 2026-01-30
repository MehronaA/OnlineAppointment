using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorScheduleException.Commands;
using OnlineAppointment.Application.DoctorScheduleException.DTOs;
using OnlineAppointment.Application.DoctorScheduleException.Mappers;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorScheduleException.Handlers
{
    public class UpdateDoctorScheduleExceptionCommandHandler(IDoctorScheduleExceptionRepository doctorScheduleExceptionRepository,
        IDoctorRepository doctorRepository,
        IDoctorWorkingHourRepository doctorWorkingHourRepository,
        IValidator<UpdateDoctorScheduleExceptionCommand> validator, IUnitOfWork unitOfWork) 
        : ICommandHandler<UpdateDoctorScheduleExceptionCommand, Result<DoctorScheduleExceptionResponseDTO>>
    {
        public async Task<Result<DoctorScheduleExceptionResponseDTO>> HandleAsync(UpdateDoctorScheduleExceptionCommand command)
        {
            var validationResult = validator.Validate(command);
            if (!validationResult.IsValid)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail(string.Join("; ", validationResult.Errors.Select(e => e)), ErrorType.Validation);

            var exceptionExists = await doctorScheduleExceptionRepository.GetItemByIdAsync(command.Id.Value);
            if (exceptionExists is null)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Exception not found", ErrorType.NotFound);

            var doctorExists = await doctorRepository.GetItemByIdAsync(command.DoctorId.Value);
            if (doctorExists is null)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Doctor with given ID not found", ErrorType.NotFound);

            var doctorScheduleExceptionExistsByDate = await doctorScheduleExceptionRepository.CheckDuplicateByDate(command.DoctorId.Value, command.Date.Value);
            if (doctorScheduleExceptionExistsByDate is not null)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Doctor has exception that date", ErrorType.Conflict);

            var workingHour = await doctorWorkingHourRepository.CheckingTheWorkingHourByDate(command.DoctorId.Value, command.Date.Value);
            if (workingHour is null)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Doctor is already off that date", ErrorType.Conflict);

            var isOutsideWorkingHours = command.TimeFrom < workingHour.BreakTimeTo &&
                    command.TimeTo > workingHour.BreakTimeFrom &&
                    command.TimeFrom < workingHour.TimeFrom || command.TimeTo > workingHour.TimeTo;
            if (isOutsideWorkingHours)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Exception time is outside working hours or in break time");
            try { 
            await doctorScheduleExceptionRepository.UpdateItemAsync(command.ToEntity());
            await unitOfWork.SaveChanges();
            }
            catch (Exception ex)
            {
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }
            return Result<DoctorScheduleExceptionResponseDTO>.Ok(exceptionExists.ToDTO());
           
            
        }
    }
}
