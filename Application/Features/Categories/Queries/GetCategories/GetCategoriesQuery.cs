using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Categories.DTOs;
using MediatR;

namespace Application.Features.Categories.Queries.GetCategories
{
    public record GetCategoriesQuery(
        string? SearchTerm = null,
        bool? IsActive = null,
        int PageNumber = 1,
        int PageSize = 10
    ) : IRequest<IEnumerable<CategoryDto>>;
}