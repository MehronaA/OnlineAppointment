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
    public class CreateUserCommandHandler(IJWTService jWTService, 
        IUserRepository userRepository,
        IDoctorRepository doctorRepository,
        IValidator<CreateUserCommand> validator,
        IUnitOfWork unitOfWork) 
        : ICommandHandler<CreateUserCommand, Result<UserResponseDTO>>
    {
        public async Task<Result<UserResponseDTO>> HandleAsync(CreateUserCommand command)
        {
            var validationResult=validator.Validate(command);
            if(!validationResult.IsValid)
                return Result<UserResponseDTO>.Fail(string.Join("; ", validationResult.Errors.Select(e => e)), ErrorType.Validation);

            var phoneExists = await userRepository.GetByPhoneNumber(command.PhoneNumber);
            if (phoneExists is not null)
                return Result<UserResponseDTO>.Fail("User with given phone exists",ErrorType.Conflict);

            if (command.DoctorId is not null) 
            {
                var doctorExists = await doctorRepository.GetItemByIdAsync(command.DoctorId.Value);
                if (doctorExists is null)
                    return Result<UserResponseDTO>.Fail("Doctor not found");
                var doctorHasAccount = await userRepository.GetUserByDoctorId(command.DoctorId.Value);
                if (doctorHasAccount is not null)
                    return Result<UserResponseDTO>.Fail("Doctor already has acoount");
            }


            var passwordHash =jWTService.GenerateHash(command.Password);

            var entity = command.ToEntity(passwordHash);
            try { 
            await userRepository.CreateItemAsync(entity);
            await unitOfWork.SaveChanges();
            return Result<UserResponseDTO>.Ok(entity.ToDto());

            }
            catch (Exception ex)
            {
                return Result<UserResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }

        }
    }
}
