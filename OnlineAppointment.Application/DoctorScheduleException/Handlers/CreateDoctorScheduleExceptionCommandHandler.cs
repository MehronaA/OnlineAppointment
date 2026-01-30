using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.DTOs;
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
    internal class CreateDoctorScheduleExceptionCommandHandler(IDoctorScheduleExceptionRepository doctorScheduleExceptionRepository,
        IDoctorRepository doctorRepository,
        IDoctorWorkingHourRepository doctorWorkingHourRepository,
        IValidator<CreateDoctorScheduleExceptionCommand> validator, IUnitOfWork unitOfWork) 
        : ICommandHandler<CreateDoctorScheduleExceptionCommand, Result<DoctorScheduleExceptionResponseDTO>>
    {
        public async Task<Result<DoctorScheduleExceptionResponseDTO>> HandleAsync(CreateDoctorScheduleExceptionCommand command)
        {
           var validationResult = validator.Validate(command);
            if (!validationResult.IsValid)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail(string.Join("; ", validationResult.Errors.Select(e => e)), ErrorType.Validation);
            
            var doctorExists= await doctorRepository.GetItemByIdAsync(command.DoctorId);
            if (doctorExists is null)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Doctor with given ID not found", ErrorType.NotFound);
            
            var doctorScheduleExceptionExistsByDate= await doctorScheduleExceptionRepository.CheckDuplicateByDate(command.DoctorId, command.Date);
            if (doctorScheduleExceptionExistsByDate is not null)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Doctor has exception that date", ErrorType.Conflict);

            var workingHour = await doctorWorkingHourRepository.CheckingTheWorkingHourByDate(command.DoctorId, command.Date);
            if (workingHour is null)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Doctor is already off that date", ErrorType.Conflict);

            var isOutsideWorkingHours = command.TimeFrom < workingHour.TimeFrom || command.TimeTo > workingHour.TimeTo;
            if (isOutsideWorkingHours)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Outside working hours",ErrorType.Conflict);

            var overlapsBreak = command.TimeFrom < workingHour.BreakTimeTo && command.TimeTo > workingHour.BreakTimeFrom;
            if (overlapsBreak)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Overlaps break time", ErrorType.NotFound);



            var entity = command.ToEntity();

            try { 
            await doctorScheduleExceptionRepository.CreateItemAsync(command.ToEntity());
            await unitOfWork.SaveChanges();
            }
            catch (Exception ex)
            {
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }

            return Result<DoctorScheduleExceptionResponseDTO>.Ok(entity.ToDTO());

        }
    }
}
