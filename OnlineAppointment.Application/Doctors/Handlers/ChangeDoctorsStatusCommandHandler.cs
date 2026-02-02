using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.Commands;
using OnlineAppointment.Application.Doctors.DTOs;
using OnlineAppointment.Application.Doctors.Mappers;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Doctors.Handlers
{
    public class ChangeDoctorsStatusCommandHandler(IDoctorRepository doctorRepository, IUnitOfWork unitOfWork) : ICommandHandler<ChangeStatusCommand, Result<DoctorResponseDTO>>
    {
        public async Task<Result<DoctorResponseDTO>> HandleAsync(ChangeStatusCommand command)
        {
            var idCheck = await doctorRepository.GetItemByIdAsync(command.Id);
            if (idCheck is null)
                return Result<DoctorResponseDTO>.Fail("Doctor not found", ErrorType.NotFound);

            try { 
            await doctorRepository.ChangeStatus(command.Id, command.IsActive);
            await unitOfWork.SaveChanges();
            var resultOfMapping = idCheck.ToDTO();
            return Result<DoctorResponseDTO>.Ok(resultOfMapping);
            }
            catch (Exception ex)
            {
                return Result<DoctorResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }

            

        }
    }
}
