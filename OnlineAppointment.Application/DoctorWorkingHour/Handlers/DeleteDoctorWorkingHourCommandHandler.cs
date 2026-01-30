using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorWorkingHour.Command;
using OnlineAppointment.Application.DoctorWorkingHour.DTOs;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorWorkingHour.Handlers
{
    internal class DeleteDoctorWorkingHourCommandHandler(IDoctorWorkingHourRepository doctorWorkingHourRepository, IUnitOfWork unitOfWork) : ICommandHandler<DeleteDoctorWorkingHourCommand, Result<string>>
    {
        public async Task<Result<string>> HandleAsync(DeleteDoctorWorkingHourCommand command)
        {
            var itemExist = await doctorWorkingHourRepository.GetItemByIdAsync(command.Id);
            if (itemExist is null)
                return Result<string>.Fail("Item not found",ErrorType.NotFound);

            try { 
            await doctorWorkingHourRepository.DeleteItemAsync(command.Id);
            await unitOfWork.SaveChanges();
            }
            catch (Exception ex)
            {
                return Result<DoctorWorkingHourResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }

            return Result<string>.Ok("Item deleted successfully");
        }
    }
}
