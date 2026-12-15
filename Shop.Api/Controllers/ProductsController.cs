using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Application.Features.Products.Queries.GetProducts;
using Application.Features.Products.Commands.CreateProduct;
using MediatR;

namespace Shop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ILogger<ProductsController> _logger;
        private readonly ISender _sender;

        public ProductsController(ILogger<ProductsController> logger, ISender sender)
        {
            _logger = logger;
            _sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var query = new GetProductsQuery(pageNumber, pageSize);
            var result = await _sender.Send(query, cancellationToken);
            var products = result.ToList();

            _logger.LogInformation(
                "Retrieved {Count} products for page {PageNumber} with page size {PageSize}.",
                products.Count,
                pageNumber,
                pageSize
            );

            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(command, cancellationToken);
            return Created($"/api/products/{result.Id}", result);
        }
    }
}
