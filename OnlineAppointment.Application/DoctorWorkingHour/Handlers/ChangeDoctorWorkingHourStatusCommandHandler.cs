using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorSpecialty.DTOs;
using OnlineAppointment.Application.DoctorWorkingHour.Command;
using OnlineAppointment.Application.DoctorWorkingHour.DTOs;
using OnlineAppointment.Application.DoctorWorkingHour.Mappers;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorWorkingHour.Handlers
{
    internal class ChangeDoctorWorkingHourStatusCommandHandler(IDoctorWorkingHourRepository doctorWorkingHourRepository, IUnitOfWork unitOfWork) : ICommandHandler<ChangeDoctorWorkingHourStatusCommand, Result<DoctorWorkingHourResponseDTO>>
    {
        public async Task<Result<DoctorWorkingHourResponseDTO>> HandleAsync(ChangeDoctorWorkingHourStatusCommand command)
        {
            var itemExists = await doctorWorkingHourRepository.GetItemByIdAsync(command.Id);
            if (itemExists is null)
                return Result<DoctorWorkingHourResponseDTO>.Fail("Item not found");
            try
            {
                await doctorWorkingHourRepository.ChangeItemsStatusAsync(command.Id, command.IsActive);
                await unitOfWork.SaveChanges();
                return Result<DoctorWorkingHourResponseDTO>.Ok(itemExists.ToDto());

            }
            catch (Exception ex)
            {
                return Result<DoctorWorkingHourResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }
           
        }
    }
}
