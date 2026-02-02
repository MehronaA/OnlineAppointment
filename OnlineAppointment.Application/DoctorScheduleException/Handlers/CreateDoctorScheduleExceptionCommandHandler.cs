using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.DTOs;
using OnlineAppointment.Application.DoctorScheduleException.Commands;
using OnlineAppointment.Application.DoctorScheduleException.DTOs;
using OnlineAppointment.Application.DoctorScheduleException.Mappers;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Enums;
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

            var doctorExists = await doctorRepository.GetItemByIdAsync(command.DoctorId);
            if (doctorExists is null)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Doctor with given ID not found", ErrorType.NotFound);

            var existingException = await doctorScheduleExceptionRepository.CheckDuplicateByDate(command.DoctorId, command.Date);
            if (existingException is not null)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Doctor has exception that date", ErrorType.Conflict);

            if (command.Type == ScheduleExceptionType.Cancelled)
            {
                var cancelledEntity = command.ToEntity();

                try
                {
                    await doctorScheduleExceptionRepository.CreateItemAsync(cancelledEntity);
                    await unitOfWork.SaveChanges();
                }
                catch
                {
                    return Result<DoctorScheduleExceptionResponseDTO>.Fail("Internal server error", ErrorType.Internal);
                }

                return Result<DoctorScheduleExceptionResponseDTO>.Ok(cancelledEntity.ToDTO());
            }

            var workingHour = await doctorWorkingHourRepository.CheckingTheWorkingHourByDate(command.DoctorId, command.Date);
            if (workingHour is null)
            {
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Doctor has no working hours for that date", ErrorType.Conflict);
            }

            var isOutsideWorkingHours =
                command.TimeFrom < workingHour.TimeFrom ||
                command.TimeTo > workingHour.TimeTo;

            if (isOutsideWorkingHours)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Outside working hours", ErrorType.Conflict);

            var overlapsBreak =
                command.TimeFrom < workingHour.BreakTimeTo &&
                command.TimeTo > workingHour.BreakTimeFrom;

            if (overlapsBreak)
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Overlaps break time", ErrorType.Conflict);

            var entity = command.ToEntity();

            try
            {
                await doctorScheduleExceptionRepository.CreateItemAsync(entity);
                await unitOfWork.SaveChanges();
                return Result<DoctorScheduleExceptionResponseDTO>.Ok(entity.ToDTO());

            }
            catch
            {
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }


        }
        }
    }

