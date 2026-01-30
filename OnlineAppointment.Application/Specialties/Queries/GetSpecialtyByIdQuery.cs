using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Application.Specialties.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Specialties.Queries
{
    public class GetSpecialtyByIdQuery(int id) : IQuery<Result<SpecialtyResponseDTO>>
    {
        public int Id = id;
    }
}
