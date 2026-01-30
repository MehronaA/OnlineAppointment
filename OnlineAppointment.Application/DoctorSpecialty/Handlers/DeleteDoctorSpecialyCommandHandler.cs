using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorSpecialty.Commands;
using OnlineAppointment.Application.DoctorSpecialty.DTOs;
using OnlineAppointment.Application.DoctorSpecialty.Mappers;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorSpecialty.Handlers
{
    public class DeleteDoctorSpecialyCommandHandler(IDoctorSpecialtyRepository doctorSpecialtyRepository,
        IUnitOfWork unitOfWork) : ICommandHandler<DeleteDoctorSpecialtyCommand, Result<string>>
    {
        public async Task<Result<string>> HandleAsync(DeleteDoctorSpecialtyCommand command)
        {
            var entity= command.ToEntity();
            try { 
            await doctorSpecialtyRepository.DeleteItemAsync(entity);
            await unitOfWork.SaveChanges();
            }
            catch (Exception ex)
            {
                return Result<DoctorSpecialtyResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }

            return Result<string>.Ok(null, "Deleted successfully");
        }
    }
}
