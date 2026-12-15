using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation.Validators;
using FluentValidation;
namespace Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryCommandValidator()
        {
            RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Category name is required.")
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Category name cannot contain only whitespace.")
            .MaximumLength(100)
            .WithMessage("Category name cannot exceed 100 characters.");
        }
    }
}