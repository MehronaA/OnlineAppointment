using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.Commands;
using OnlineAppointment.Application.Doctors.DTOs;
using OnlineAppointment.Application.Doctors.Mappers;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Doctors.Handlers
{
    public class UpdateDoctorCommanHandler(IDoctorRepository doctorRepository,
        IValidator<UpdateDoctorCommand> validator, IUnitOfWork unitOfWork)
        : ICommandHandler<UpdateDoctorCommand, Result<DoctorResponseDTO>>
    {
        public async Task<Result<DoctorResponseDTO>> HandleAsync(UpdateDoctorCommand command)
        {
            var validationResult= validator.Validate(command);
            if (!validationResult.IsValid)
                return Result<DoctorResponseDTO>.Fail(string.Join("; ", validationResult.Errors.Select(e => e)), ErrorType.Validation);

            var itemExists = await doctorRepository.GetItemByIdAsync(command.Id);

            if (itemExists == null)
                return Result<DoctorResponseDTO>.Fail("Doctor to update not found", ErrorType.NotFound);
            try { 
            await doctorRepository.UpdateItemAsync(command.Id, command.FullName);
            await unitOfWork.SaveChanges();
            return Result<DoctorResponseDTO>.Ok(itemExists.ToDTO());

            }
            catch (Exception ex)
            {
                return Result<DoctorResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }

        }
    }
}
