using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorWorkingHour.Command;
using OnlineAppointment.Application.DoctorWorkingHour.DTOs;
using OnlineAppointment.Application.DoctorWorkingHour.Mappers;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorWorkingHour.Handlers
{
    public class CreateDoctorWorkingHourCommandHandler(IDoctorWorkingHourRepository doctorWorkingHourRepository,
        IDoctorRepository doctorRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateDoctorWorkinHourCommand> validator) 
        : ICommandHandler<CreateDoctorWorkinHourCommand, Result<DoctorWorkingHourResponseDTO>>
    {
        public async Task<Result<DoctorWorkingHourResponseDTO>> HandleAsync(CreateDoctorWorkinHourCommand command)
        {
            var validationResult= validator.Validate(command);
            if(!validationResult.IsValid)
                return Result<DoctorWorkingHourResponseDTO>.Fail(string.Join("; ", validationResult.Errors.Select(e => e)), ErrorType.Validation);

            var doctorExists= await doctorRepository.GetItemByIdAsync(command.DoctorId);
            if (doctorExists is null)
                return Result<DoctorWorkingHourResponseDTO>.Fail("Doctor not found", ErrorType.NotFound);

            var doctorsWorkingHourExists = await doctorWorkingHourRepository.GetItemByDayOFWeek(command.DoctorId, command.DayOfWeek);
            if (doctorsWorkingHourExists is not null)
                return Result<DoctorWorkingHourResponseDTO>.Fail("Doctors day of week is busy");
            var entity= command.ToEntity();
            try { 
            await doctorWorkingHourRepository.CreateItemAsync(entity);
            await unitOfWork.SaveChanges();
            return Result<DoctorWorkingHourResponseDTO>.Ok(entity.ToDto());

            }
            catch (Exception ex)
            {
                return Result<DoctorWorkingHourResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }

        }
    }
}
