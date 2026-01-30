using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.DTOs;
using OnlineAppointment.Application.DoctorSpecialty.DTOs;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Doctors.Queries
{
    public class GetDoctorsBySpecialtyQuery(int id):IQuery<Result<List<DoctorResponseDTO>>>
    {
        public int Id = id;
    }
}
