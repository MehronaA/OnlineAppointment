using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.DTOs;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Application.Specialties.Commands;
using OnlineAppointment.Application.Specialties.DTOs;
using OnlineAppointment.Application.Specialties.Mappers;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Specialties.Handlers
{
    internal class UpdateSpecialtyCommandHandler(ISpecialtyRepository specialtyRepository,
        IValidator<UpdateSpecialtyCommand> validator, IUnitOfWork unitOfWork) 
        : ICommandHandler<UpdateSpecialtyCommand, Result<SpecialtyResponseDTO>>
    {
        public async Task<Result<SpecialtyResponseDTO>> HandleAsync(UpdateSpecialtyCommand command)
        {
            var validationResult= validator.Validate(command);
            if(!validationResult.IsValid)
                return Result<SpecialtyResponseDTO>.Fail(string.Join("; ", validationResult.Errors.Select(e => e)), ErrorType.Validation);

            var itemExist = await specialtyRepository.GetItemByIdAsync(command.Id);
            if (itemExist is null)
                return Result<SpecialtyResponseDTO>.Fail("Specialty not found", ErrorType.NotFound);

            try
            {
                await specialtyRepository.UpdateItemAsync(command.Id, command.Name);
                await unitOfWork.SaveChanges();
                return Result<SpecialtyResponseDTO>.Ok(itemExist.ToDTO());

            }
            catch (Exception ex)
            {
                return Result<SpecialtyResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }
        }
    }
}
