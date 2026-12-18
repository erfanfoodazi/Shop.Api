using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Categories.Commands.CreateCategory;
using Application.Features.Categories.Commands.DeactivateCategory;
using Application.Features.Categories.Commands.ActivateCategory;
using Application.Features.Categories.Queries.GetCategories;
using Application.Features.Categories.Queries.GetCategoryById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Shop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ISender _sender;
        private readonly ILogger<CategoriesController> _logger;
        public CategoriesController(ISender sender, ILogger<CategoriesController> logger)
        {
            _sender = sender;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories([FromBody] GetCategoriesQuery categoriesQuery,
            CancellationToken cancellationToken = default)
        {
            var query = new GetCategoriesQuery(
                categoriesQuery.SearchTerm,
                categoriesQuery.IsActive,
                categoriesQuery.PageNumber,
                categoriesQuery.PageSize);
            var categories = await _sender.Send(query, cancellationToken);

            _logger.LogInformation(
            "Retrieved {Count} Categories",
            categories.Count());

            return Ok(categories);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryCommand command, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(command, cancellationToken);
            _logger.LogInformation($"new Category: \n Id : {result.Id}\n Name : {result.Name}\ncreated");
            return CreatedAtAction(
            nameof(GetCategoryById),
            new { Id = result.Id },
            result);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCategoryById(
        int id,
        CancellationToken cancellationToken)
        {
            var query = new GetCategoryByIdQuery(id);

            var category = await _sender.Send(
                query,
                cancellationToken
            );

            _logger.LogInformation(
                "Category {CategoryId} found: {CategoryName}",
                category.Id,
                category.Name
            );

            return Ok(category);
        }

        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> DeactivateCategory(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Deactivating category {CategoryId}.", id);

            var command = new DeactivateCategoryCommand(id);
            var result = await _sender.Send(command, cancellationToken);

            _logger.LogInformation("Category {CategoryId} deactivated successfully.", id);

            return Ok(result);
        }

        [HttpPatch("{id:int}/activate")]
        public async Task<IActionResult> ActivateCategory(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Activating category {CategoryId}.", id);

            var command = new ActivateCategoryCommand(id);
            var result = await _sender.Send(command, cancellationToken);

            _logger.LogInformation("Category {CategoryId} activated successfully.", id);

            return Ok(result);
        }
    }
}