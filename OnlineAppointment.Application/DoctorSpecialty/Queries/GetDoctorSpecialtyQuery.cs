using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.DoctorSpecialty.DTOs;
using OnlineAppointment.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.DoctorSpecialty.Queries
{
    public class GetDoctorSpecialtyQuery:IQuery<Result<List<DoctorSpecialtyResponseDTO>>>
    {

    }
}
