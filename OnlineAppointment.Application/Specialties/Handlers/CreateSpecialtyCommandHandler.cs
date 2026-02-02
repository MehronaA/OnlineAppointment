using OnlineAppointment.Application.Common.Results;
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
    public class CreateSpecialtyCommandHandler(ISpecialtyRepository specialtyRepository,
        IValidator<CreateSpecialtyCommand> validator,IUnitOfWork unitOfWork) 
        : ICommandHandler<CreateSpecialtyCommand, Result<SpecialtyResponseDTO>>
    {
        public async Task<Result<SpecialtyResponseDTO>> HandleAsync(CreateSpecialtyCommand command)
        {
            var validationResult= validator.Validate(command);
            if (!validationResult.IsValid)
                return Result<SpecialtyResponseDTO>.Fail(string.Join("; ", validationResult.Errors.Select(e => e)), ErrorType.Validation);

            var itemExists= await specialtyRepository.GetItemByNameAsync(command.Name);
            if (itemExists is not null)
                return Result<SpecialtyResponseDTO>.Fail("Specialty with this name eixsts", ErrorType.Conflict);

            var entity = command.ToEntity();
            try { 
            await specialtyRepository.CreateItemAsync(entity);
            await unitOfWork.SaveChanges();
            return Result<SpecialtyResponseDTO>.Ok(entity.ToDTO(), null);

            }
            catch (Exception ex)
            {
                return Result<SpecialtyResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }

            
        }
    }
}
