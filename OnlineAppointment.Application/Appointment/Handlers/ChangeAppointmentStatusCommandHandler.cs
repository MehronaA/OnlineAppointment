using OnlineAppointment.Application.Admin.DTOs;
using OnlineAppointment.Application.Appointment.Commands;
using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Application.Appointment.Mappers;
using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Appointment.Handlers
{
    public class ChangeAppointmentStatusCommandHandler(IAppointmentRepository appointmentRepository, IUnitOfWork unitOfWork) : ICommandHandler<ChangeAppoinmentStatusCommand, Result<AppointmentResponseDTO>>
    {
        public async Task<Result<AppointmentResponseDTO>> HandleAsync(ChangeAppoinmentStatusCommand command)
        {
            var itemExist = await appointmentRepository.GetItemByIdAsync(command.Id);
            if (itemExist == null)
                return Result<AppointmentResponseDTO>.Fail("Appointment not found", ErrorType.NotFound);

            try { 
            await appointmentRepository.ChangeItemStatus(command.Id, command.Status);
            await unitOfWork.SaveChanges();
            return Result<AppointmentResponseDTO>.Ok(itemExist.ToDTO());

            }
            catch (Exception ex)
            {
                return Result<AppointmentResponseDTO>.Fail("Internal server error", ErrorType.Internal);
            }

        }
    }
}
