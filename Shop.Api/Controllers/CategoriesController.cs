using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Categories.Queries.GetCategories;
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

        [HttpGet("GetCategories")]
        public async Task<IActionResult> GetCategories(CancellationToken cancellationToken = default)
        {
            var query = new GetCategoriesQuery();
            var categories = await _sender.Send(query, cancellationToken);

            _logger.LogInformation($"Retrieved {categories.Count()} Categories");

            return Ok(categories);
        }

        
    }
}