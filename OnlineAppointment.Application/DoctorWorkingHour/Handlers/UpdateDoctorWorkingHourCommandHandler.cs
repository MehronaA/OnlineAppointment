using OnlineAppointment.Application.Common.Results;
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
    internal class UpdateDoctorWorkingHourCommandHandler(IDoctorWorkingHourRepository doctorWorkingHourRepository,
        IValidator<UpdateDoctorWorkingHourCommand> validator, IUnitOfWork unitOfWork) 
        : ICommandHandler<UpdateDoctorWorkingHourCommand, Result<DoctorWorkingHourResponseDTO>>
    {
        public async Task<Result<DoctorWorkingHourResponseDTO>> HandleAsync(UpdateDoctorWorkingHourCommand command)
        {
            var validationResult= validator.Validate(command);
            if(!validationResult.IsValid)
                return Result<DoctorWorkingHourResponseDTO>.Fail(string.Join("; ", validationResult.Errors.Select(e => e)), ErrorType.Validation);

            var itemExist = await doctorWorkingHourRepository.GetItemByIdAsync(command.Id);
            if (itemExist is null)
                return Result<DoctorWorkingHourResponseDTO>.Fail("Item doesnt exists");

            try { 
            await doctorWorkingHourRepository.UpdateItemAsync(command.ToEntity());
            await unitOfWork.SaveChanges();
            return Result<DoctorWorkingHourResponseDTO>.Ok(itemExist.ToDto());

            }
            catch (Exception ex)
            {
                return Result<DoctorWorkingHourResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }


            
        }
    }
}
