using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Features.Categories.Commands.DeactivateCategory
{
    public class DeactivateCategoryValidator : AbstractValidator<DeactivateCategoryCommand>
    {
        public DeactivateCategoryValidator()
        {
            RuleFor(x => x.categoryId)
                .GreaterThan(0).WithMessage("Category Id must be greater than zero.");
        }
    }
}
