using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Features.Orders.DTOs
{
    public record OrderItemDto(
        int Id,
        int ProductId,
        string ProductName,
        decimal UnitPrice,
        int Quantity
    );

    public record OrderDto(
        int Id,
        int UserId,
        decimal TotalPrice,
        int Status,
        DateTime CreatedAt,
        ICollection<OrderItemDto> Items
    );
}
