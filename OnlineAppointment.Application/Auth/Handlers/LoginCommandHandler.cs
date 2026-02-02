using OnlineAppointment.Application.Admin.Mappers;
using OnlineAppointment.Application.Auth.Commands;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Entities;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Auth.Handlers
{
    public class LoginCommandHandler(IUserRepository userRepository,
        IJWTService jWTService,
        IValidator<LoginCommand> validator) : ICommandHandler<LoginCommand, Result<string>>
    {
        public async Task<Result<string>> HandleAsync(LoginCommand command)
        {
            var validationResult= validator.Validate(command);
            if(!validationResult.IsValid)
                return Result<string>.Fail(string.Join("; ", validationResult.Errors.Select(e => e)), ErrorType.Validation);

            var user = await userRepository.GetByPhoneNumber(command.PhoneNumber);
            if (user is null)
                return Result<string>.Fail("User with this phone number not found",ErrorType.NotFound);


            var verify = jWTService.PasswordCheck(command.Password, user.PasswordHash);
            if (!verify)
                return Result<string>.Fail("Phone number or password incorrect",ErrorType.Conflict);
            
            if (!user.IsActive)
                return Result<string>.Fail("Your account has been blocked. Please contact to administrator", ErrorType.Conflict);

            var token = jWTService.GenerateToken(user);

            return Result<string>.Ok(token);


        }
    }
}
