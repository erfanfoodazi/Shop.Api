using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Categories.DTOs;
using MediatR;

namespace Application.Features.Categories.Commands.ActivateCategory
{
    public record ActivateCategoryCommand(int categoryId) : IRequest<CategoryDto>;
}
