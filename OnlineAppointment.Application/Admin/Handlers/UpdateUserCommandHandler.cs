using OnlineAppointment.Application.Admin.Commands;
using OnlineAppointment.Application.Admin.DTOs;
using OnlineAppointment.Application.Admin.Mappers;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Entities;
using OnlineAppointment.Domain.Enums;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Admin.Handlers
{
    public class UpdateUserCommandHandler(IUserRepository userRepository, IValidator<UpdateUserCommand> validator, IUnitOfWork unitOfWork) : ICommandHandler<UpdateUserCommand, Result<UserResponseDTO>>
    {
        public async Task<Result<UserResponseDTO>> HandleAsync(UpdateUserCommand command)
        {
            var validationResult = validator.Validate(command);
            if(!validationResult.IsValid)
                return Result<UserResponseDTO>.Fail(string.Join("; ", validationResult.Errors.Select(e => e)), ErrorType.Validation);

            var item= await userRepository.GetItemByIdAsync(command.Id);
            if (item is null)
                return Result<UserResponseDTO>.Fail("User not found", ErrorType.NotFound);

            if (item.Status == AdminStatus.Doctor)
                return Result<UserResponseDTO>.Fail("User that status is doctorStatus cammot be updated",ErrorType.Conflict);

            try { 
            await userRepository.UpdateItemAsync(command.Id, command.Status);
            await unitOfWork.SaveChanges();
            }
            catch (Exception ex)
            {
                return Result<UserResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }
            return Result<UserResponseDTO>.Ok(item.ToDto());
        }
    }
}
