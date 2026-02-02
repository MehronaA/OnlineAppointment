using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorScheduleException.DTOs;
using OnlineAppointment.Application.DoctorSpecialty.Commands;
using OnlineAppointment.Application.DoctorSpecialty.DTOs;
using OnlineAppointment.Application.DoctorSpecialty.Mappers;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorSpecialty.Handlers
{
    public class CreateDoctorSpecialtyCommandHandler(IDoctorRepository doctorRepository,
        ISpecialtyRepository specialtyRepository,
        IDoctorSpecialtyRepository doctorSpecialtyRepository,
        IValidator<CreateDoctorSpecialtyCommand> validator, IUnitOfWork unitOfWork) 
        : ICommandHandler<CreateDoctorSpecialtyCommand, Result<DoctorSpecialtyResponseDTO>>
    {
        public async Task<Result<DoctorSpecialtyResponseDTO>> HandleAsync(CreateDoctorSpecialtyCommand command)
        {
            var validationResult= validator.Validate(command);
            if (!validationResult.IsValid)
                return Result<DoctorSpecialtyResponseDTO>.Fail(string.Join("; ", validationResult.Errors.Select(e => e)), ErrorType.Validation);

            var doctorExists = await doctorRepository.GetItemByIdAsync(command.DoctorId);
            if (doctorExists is null)
                return Result<DoctorSpecialtyResponseDTO>.Fail("Doctor not found", ErrorType.NotFound);

            var specialtyExists = await specialtyRepository.GetItemByIdAsync(command.SpecialtyId);
            if (specialtyExists is null)
                return Result<DoctorSpecialtyResponseDTO>.Fail("Specialty not found", ErrorType.NotFound);

            var doctorSpecialtyExists = await doctorSpecialtyRepository.ExistAsync(command.DoctorId, command.SpecialtyId);
            if (doctorSpecialtyExists)
                return Result<DoctorSpecialtyResponseDTO>.Fail("Relation already exists", ErrorType.Conflict);

            var entity = command.ToEntity();
            try { 
            await doctorSpecialtyRepository.CreateItemAsync(entity);
            await unitOfWork.SaveChanges();
            var createDbResponse = await doctorSpecialtyRepository.GetCreatedItemAscyn(command.ToEntity());
            return Result<DoctorSpecialtyResponseDTO>.Ok(command.ToDto(createDbResponse.doctorName, createDbResponse.specialtyName));
            }
            catch (Exception ex)
            {
                return Result<DoctorSpecialtyResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }

            

        }
    }
}
