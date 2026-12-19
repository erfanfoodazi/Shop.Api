using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Features.Products.DTOs
{
    public record ProductDto(
        int Id,
        string Name,
        decimal Price,
        int Quantity,
        int CategoryId,
        int SellerId
    );
}