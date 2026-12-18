using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Application.Features.Products.Queries.GetProducts;
using Application.Features.Products.Commands.CreateProduct;
using MediatR;
using Application.Features.Products.Queries.GetProductById;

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
        public async Task<IActionResult> GetProducts([FromBody] GetProductsQuery productsQuery,
            CancellationToken cancellationToken = default)
        {
            var query = new GetProductsQuery(
                productsQuery.PageNumber,
                productsQuery.PageSize,
                productsQuery.SearchTerm,
                productsQuery.CategoryId,
                productsQuery.IsActive,
                productsQuery.MinPrice,
                productsQuery.MaxPrice);
            var result = await _sender.Send(query, cancellationToken);
            var products = result.ToList();

            _logger.LogInformation(
                "Retrieved {Count} products for page {PageNumber} with page size {PageSize}.",
                products.Count,
                productsQuery.PageNumber,
                productsQuery.PageSize
            );

            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(command, cancellationToken);
            return CreatedAtAction(
                nameof(GetProductById)
                , new { id = result.Id }
                , result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProductById(int Id, CancellationToken cancellationToken)
        {
            var query = new GetProductByIdQuery(Id);
            var product = await _sender.Send(query, cancellationToken);
            return Ok(product);
        }
    }
}
