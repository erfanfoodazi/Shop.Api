using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;

namespace Application.Features.Categories.Commands.ActivateCategory
{
    public class ActivateCategoryValidator : AbstractValidator<ActivateCategoryCommand>
    {
        public ActivateCategoryValidator()
        {
            RuleFor(x => x.categoryId)
                .GreaterThan(0).WithMessage("Category Id must be greater than zero.");
        }
    }
}
