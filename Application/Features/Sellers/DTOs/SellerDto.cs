using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Features.Sellers.DTOs
{
    public record SellerDto(
        int Id,
        int UserId,
        string Name,
        string Email,
        bool IsActive
    );
}
