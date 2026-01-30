using OnlineAppointment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Interfaces
{
    public interface IJWTService
    {
        public string GenerateHash(string password);
        public string GenerateToken(User user);
        public bool PasswordCheck(string password, string passwordHash);
    }
}
