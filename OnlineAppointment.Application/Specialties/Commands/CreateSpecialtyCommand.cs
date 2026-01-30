using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Application.Specialties.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Specialties.Commands
{
    public class CreateSpecialtyCommand:ICommand<Result<SpecialtyResponseDTO>>
    {
        public string Name { get; set; } = null!;
    }
}
