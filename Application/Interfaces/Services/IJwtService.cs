using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    public interface IJwtService
    {
        string GenerateAccessToken(
        int userId,
        string email,
        IEnumerable<string> roles);
    }
}