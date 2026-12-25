using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Features.Carts.DTOs
{
    public record CartItemDto(
        int Id,
        int ProductId,
        int Quantity
    );

    public record CartDto(
        int Id,
        int UserId,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        ICollection<CartItemDto> Items
    );
}
