using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Categories.DTOs;
using Application.Features.Products.DTOs;
using Application.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Categories.Queries.GetCategories
{
    public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, IEnumerable<CategoryDto>>
    {
        private readonly ICategoryRepository _categoryRepository;
        public GetCategoriesQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<IEnumerable<CategoryDto>> Handle(
            GetCategoriesQuery query,
            CancellationToken cancellationToken
        )
        {
            var categories = await _categoryRepository.SearchAsync(
                query.SearchTerm,
                query.IsActive,
                query.PageNumber,
                query.PageSize,
                cancellationToken);

            return categories.Select(p => new CategoryDto(
                p.Id,
                p.Name
            ));

        }
    }
}