using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Features.Users.DTOs
{
    public record UserDto(
        int Id,
        string UserName,
        string Email,
        DateTime CreatedAt,
        bool IsActive
    );
}
