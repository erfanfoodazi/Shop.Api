using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace Application.Features.Products.Commands.CreateProduct
{
    public record CreateProductCommand
    (
        string Name,
        int Quantity,
        decimal Price,
        int CategoryId
    ) : IRequest<int>;


}