using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorScheduleException.Commands;
using OnlineAppointment.Application.DoctorScheduleException.DTOs;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorScheduleException.Handlers
{
    public class DeleteDoctorScheduleExceptionCommandHandler(IDoctorScheduleExceptionRepository doctorScheduleExceptionRepository, IUnitOfWork unitOfWork) : ICommandHandler<DeleteDoctorScheduleExceptionCommand, Result<string>>
    {
        public async Task<Result<string>> HandleAsync(DeleteDoctorScheduleExceptionCommand command)
        {
            var exceptionExists= await doctorScheduleExceptionRepository.GetItemByIdAsync(command.Id);
            if (exceptionExists is null)
                return Result<string>.Fail("Exception not found",ErrorType.NotFound);

            try { 
            await doctorScheduleExceptionRepository.DeleteItemAsync(command.Id);
            await unitOfWork.SaveChanges();
            }
            catch (Exception ex)
            {
                return Result<DoctorScheduleExceptionResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }

            return Result<string>.Ok("Exception deleted successfully");


        }
    }
}
