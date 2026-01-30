using OnlineAppointment.Application.Admin.DTOs;
using OnlineAppointment.Application.Admin.Mappers;
using OnlineAppointment.Application.Admin.Queries;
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
    public class GetUserByIdQueryHandler(IUserRepository userRepository) : IQueryHandler<GetUserByIdQuery, Result<UserResponseDTO>>
    {
        public async Task<Result<UserResponseDTO>> HandleAsync(GetUserByIdQuery query)
        {
            
            var item= await userRepository.GetItemByIdAsync(query.Id);

            if (item is null)
                return Result<UserResponseDTO>.Fail("User not found", ErrorType.NotFound);

            return Result<UserResponseDTO>.Ok(item.ToDto());
        }
    }
}
