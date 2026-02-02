using OnlineAppointment.Application.Admin.Commands;
using OnlineAppointment.Application.Admin.DTOs;
using OnlineAppointment.Application.Admin.Mappers;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Admin.Handlers
{
    public class ChangeUserStatusCommandHandler(IUserRepository userRepository,IUnitOfWork unitOfWork) 
        : ICommandHandler<ChangeUserStatusCommand, Result<UserResponseDTO>>
    {
        public async Task<Result<UserResponseDTO>> HandleAsync(ChangeUserStatusCommand command)
        {
            var item = await userRepository.GetItemByIdAsync(command.Id);
            if (item is null)
                return Result<UserResponseDTO>.Fail("User not found", ErrorType.NotFound);
            try
            {
                await userRepository.ChangeItemsStatus(command.Id, command.IsActive);
                await unitOfWork.SaveChanges();
                return Result<UserResponseDTO>.Ok(item.ToDto());

            }
            catch (Exception ex)
            {
                return Result<UserResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }


        }
    }
}
