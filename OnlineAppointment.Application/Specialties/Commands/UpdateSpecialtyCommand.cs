using OnlineAppointment.Application.Common.Results;
using OnlineAppointment.Application.Interfaces;
using OnlineAppointment.Application.Specialties.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Specialties.Commands
{
    public class UpdateSpecialtyCommand : ICommand<Result<SpecialtyResponseDTO>>
    {
        [JsonIgnore]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        

    }
}
