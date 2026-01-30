using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Doctors.DTOs;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Doctors.Queries
{
    public class GetDoctorQuery:IQuery<Result<List<DoctorResponseDTO>>>
    {
        public string? FullName { get; set; }
        public bool? IsActive { get; set; }

    }
}
