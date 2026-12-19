using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Application.Features.Products.Queries.GetProducts;
using Application.Features.Products.Commands.CreateProduct;
using Application.Features.Products.Commands.DeactivateProduct;
using Application.Features.Products.Commands.ActivateProduct;
using Application.Features.Products.Commands.IncreaseStockProduct;
using Application.Features.Products.Commands.DecreaseStockProduct;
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

        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> DeactivateProduct(int id, [FromQuery] int sellerId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Deactivating product {ProductId} by seller {SellerId}.", id, sellerId);

            var command = new DeactivateProductCommand(id, sellerId);
            var result = await _sender.Send(command, cancellationToken);

            _logger.LogInformation("Product {ProductId} deactivated successfully.", id);

            return Ok(result);
        }

        [HttpPatch("{id:int}/activate")]
        public async Task<IActionResult> ActivateProduct(int id, [FromQuery] int sellerId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Activating product {ProductId} by seller {SellerId}.", id, sellerId);

            var command = new ActivateProductCommand(id, sellerId);
            var result = await _sender.Send(command, cancellationToken);

            _logger.LogInformation("Product {ProductId} activated successfully.", id);

            return Ok(result);
        }

        [HttpPatch("{id:int}/increase-stock")]
        public async Task<IActionResult> IncreaseStock(int id, [FromBody] IncreaseStockProductCommand command, CancellationToken cancellationToken = default)
        {
            if (command.productId != id)
            {
                _logger.LogWarning("Product Id mismatch: route {RouteId} vs body {BodyId}.", id, command.productId);
                return BadRequest("Product Id in body does not match route id.");
            }

            _logger.LogInformation("Increasing stock for product {ProductId} by {Quantity}.", id, command.quantity);

            var result = await _sender.Send(command, cancellationToken);

            _logger.LogInformation("Stock increased for product {ProductId}. New quantity: {Quantity}.", id, result.Quantity);

            return Ok(result);
        }

        [HttpPatch("{id:int}/decrease-stock")]
        public async Task<IActionResult> DecreaseStock(int id, [FromBody] DecreaseStockProductCommand command, CancellationToken cancellationToken = default)
        {
            if (command.productId != id)
            {
                _logger.LogWarning("Product Id mismatch: route {RouteId} vs body {BodyId}.", id, command.productId);
                return BadRequest("Product Id in body does not match route id.");
            }

            _logger.LogInformation("Decreasing stock for product {ProductId} by {Quantity}.", id, command.quantity);

            var result = await _sender.Send(command, cancellationToken);

            _logger.LogInformation("Stock decreased for product {ProductId}. New quantity: {Quantity}.", id, result.Quantity);

            return Ok(result);
        }
    }
}
