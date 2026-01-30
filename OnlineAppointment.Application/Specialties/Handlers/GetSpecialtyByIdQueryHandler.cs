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
    internal class GetSpecialtyByIdQueryHandler(ISpecialtyRepository specialtyRepository) : IQueryHandler<GetSpecialtyByIdQuery, Result<SpecialtyResponseDTO>>
    {
        public async Task<Result<SpecialtyResponseDTO>> HandleAsync(GetSpecialtyByIdQuery query)
        {
            var dbRequest= await specialtyRepository.GetItemByIdAsync(query.Id);

            if (dbRequest is null)
                return Result<SpecialtyResponseDTO>.Fail("Specialty not found", ErrorType.NotFound);

            return Result<SpecialtyResponseDTO>.Ok(dbRequest.ToDTO());
        }
    }
}
