using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.Commands;
using OnlineAppointment.Application.DoctorWorkingHour.DTOs;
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
    public class ChangeSpecilatyStatusCommandHandler(ISpecialtyRepository specialtyRepository, IUnitOfWork unitOfWork)
        : ICommandHandler<ChangeSpecialtyStatusCommand, Result<SpecialtyResponseDTO>>
    {
        public async Task<Result<SpecialtyResponseDTO>> HandleAsync(ChangeSpecialtyStatusCommand command)
        {
            var itemExists = await specialtyRepository.GetItemByIdAsync(command.Id);
            if (itemExists is null)
                return Result<SpecialtyResponseDTO>.Fail("Specialty not found",ErrorType.NotFound);

            try { 
            await specialtyRepository.ChangeStatusAsync(command.Id, command.IsActive);
            await unitOfWork.SaveChanges();
            return Result<SpecialtyResponseDTO>.Ok(itemExists.ToDTO());

            }
            catch (Exception ex)
            {
                return Result<SpecialtyResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }


        }
    }
}
