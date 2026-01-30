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
    public class GetAppointmentQueryHandler(IAppointmentRepository appointmentRepository) 
        : IQueryHandler<GetAppointmentQuery, Result<List<AppointmentResponseDTO>>>
    {
        public async Task<Result<List<AppointmentResponseDTO>>> HandleAsync(GetAppointmentQuery query)
        {
            var dbRequest = await appointmentRepository.GetItemsAsync();
            return Result<List<AppointmentResponseDTO>>.Ok(dbRequest.ToDTO());
        }
    }
}
