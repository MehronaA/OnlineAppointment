using OnlineAppointment.Application.Appointment.DTOs;
using OnlineAppointment.Application.Appointment.Mappers;
using OnlineAppointment.Application.Appointment.Queries;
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
    internal class GetAppontmetnByIdQueryHandler(IAppointmentRepository appointmentRepository) 
        : IQueryHandler<GetAppointmentByIdQuery, Result<AppointmentResponseDTO>>
    {
        public async Task<Result<AppointmentResponseDTO>> HandleAsync(GetAppointmentByIdQuery query)
        {
            var dbRequest = await appointmentRepository.GetItemByIdAsync(query.Id);
            if (dbRequest is null)
                return Result<AppointmentResponseDTO>.Fail("Appointment not found", ErrorType.NotFound);

            return Result<AppointmentResponseDTO>.Ok(dbRequest.ToDTO());
        }
    }
}
