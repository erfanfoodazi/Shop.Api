using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Features.Orders.DTOs;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Orders.Queries.GetOrders
{
    public class GetOrdersHandler : IRequestHandler<GetOrdersQuery, IEnumerable<OrderDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetOrdersHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<OrderDto>> Handle(
            GetOrdersQuery request,
            CancellationToken cancellationToken)
        {
            var orders = await _unitOfWork.Orders.GetAllAsync(
                request.PageNumber,
                request.PageSize,
                cancellationToken);

            return orders.Select(o => new OrderDto(
                o.Id,
                o.UserId,
                o.TotalPrice,
                (int)o.Status,
                o.CreatedAt,
                o.Items.Select(i => new OrderItemDto(
                    i.Id,
                    i.ProductId,
                    i.ProductName,
                    i.UnitPrice,
                    i.Quantity
                )).ToList()
            ));
        }
    }
}
