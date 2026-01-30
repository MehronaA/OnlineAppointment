using OnlineAppointment.Application.Admin.Commands;
using OnlineAppointment.Application.Admin.DTOs;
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
    public class DeleteUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork) : ICommandHandler<DeleteUserCommand, Result<string>>
    {
        public async Task<Result<string>> HandleAsync(DeleteUserCommand command)
        {
            var item= await userRepository.GetItemByIdAsync(command.Id);
            if (item is null)
                return Result<string>.Fail("User not found", ErrorType.NotFound);


            try { 
            await userRepository.DeleteItemAsync(item);
            await unitOfWork.SaveChanges();
            }
            catch (Exception ex)
            {
                return Result<UserResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }
            return Result<string>.Ok("Deleted!");

        }
    }
}
