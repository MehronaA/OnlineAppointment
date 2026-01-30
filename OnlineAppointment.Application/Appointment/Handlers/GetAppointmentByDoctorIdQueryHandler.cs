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
    internal class GetAppointmentByDoctorIdQueryHandler(IAppointmentRepository appointmentRepository,
        IDoctorRepository doctorRepository) : IQueryHandler<GetAppointmentsByDoctorIdQuery, Result<List<AppointmentResponseDTO>>>
    {
        public async Task<Result<List<AppointmentResponseDTO>>> HandleAsync(GetAppointmentsByDoctorIdQuery query)
        {
            var doctorExists= await doctorRepository.GetItemByIdAsync(query.DoctorId);
            if (doctorExists is null)
                return Result<List<AppointmentResponseDTO>>.Fail("Doctor doesn't exist", ErrorType.NotFound);

            var dbRequest= await appointmentRepository.GetItemByDoctorIdAsync(query.DoctorId);
            return Result<List<AppointmentResponseDTO>>.Ok(dbRequest.ToDTO());
        }
    }
}
