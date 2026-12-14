using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Categories.DTOs;
using MediatR;

namespace Application.Features.Categories.Queries.GetCategories
{
    public record GetCategoriesQuery
    () : IRequest<IEnumerable<CategoryDto>>;
}