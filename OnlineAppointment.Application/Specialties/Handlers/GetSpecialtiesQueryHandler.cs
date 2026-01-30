using Microsoft.EntityFrameworkCore.Storage.Internal;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Application.Specialties.DTOs;
using OnlineAppointment.Application.Specialties.Mappers;
using OnlineAppointment.Application.Specialties.Queries;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Specialties.Handlers
{
    internal class GetSpecialtiesQueryHandler(ISpecialtyRepository specialtyRepository) : IQueryHandler<GetSpecialtiesQuery, Result<List<SpecialtyResponseDTO>>>
    {
        public async Task<Result<List<SpecialtyResponseDTO>>> HandleAsync(GetSpecialtiesQuery query)
        {
            var dbRequest= await specialtyRepository.GetAllItemsAsync();

            return Result<List<SpecialtyResponseDTO>>.Ok(dbRequest.ToDTO());
        }
    }
}
