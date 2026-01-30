using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Application.Specialties.DTOs;
using OnlineAppointment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Specialties.Queries
{
    public class GetSpecialtiesQuery:IQuery<Result<List<SpecialtyResponseDTO>>>
    {
        
    }
}
