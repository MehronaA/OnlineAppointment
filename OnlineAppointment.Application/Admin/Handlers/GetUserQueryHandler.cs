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
    public class GetUserQueryHandler(IUserRepository userRepository) : IQueryHandler<GetUserQuery, Result<List<UserResponseDTO>>>
    {
        public async Task<Result<List<UserResponseDTO>>> HandleAsync(GetUserQuery query)
        {
            var dbRequest = await userRepository.GetItemsAsync();
            return Result<List<UserResponseDTO>>.Ok(dbRequest.ToDto());
        }
    }
}
