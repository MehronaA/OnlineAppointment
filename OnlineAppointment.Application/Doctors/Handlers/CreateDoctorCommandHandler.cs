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
    public class CreateDoctorCommandHandler(IDoctorRepository doctorRepository, IValidator<CreateDoctorCommand> validator,IUnitOfWork unitOfWork) 
        : ICommandHandler<CreateDoctorCommand, Result<DoctorResponseDTO>>
    {
        public async Task<Result<DoctorResponseDTO>> HandleAsync(CreateDoctorCommand command)
        { 
            var validationResult= validator.Validate(command);
            if (!validationResult.IsValid)
                return Result<DoctorResponseDTO>.Fail(string.Join("; ", validationResult.Errors.Select(e => e)), ErrorType.Validation);

            var entity = command.ToEntity();
            try { 
            await doctorRepository.CreateItemAsync(entity);
            await unitOfWork.SaveChanges();
            return Result<DoctorResponseDTO>.Ok(entity.ToDTO(), null);

            }
            catch (Exception ex)
            {
                return Result<DoctorResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }



        }
    }
}
