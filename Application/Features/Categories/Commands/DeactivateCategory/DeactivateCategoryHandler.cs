using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Categories.DTOs;
using Application.Interfaces;
using MediatR;

namespace Application.Features.Categories.Commands.DeactivateCategory
{
    public class DeactivateCategoryHandler : IRequestHandler<DeactivateCategoryCommand, CategoryDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        public DeactivateCategoryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<CategoryDto> Handle(DeactivateCategoryCommand command, CancellationToken cancellationToken)
        {
            await _unitOfWork.Categories.DeactivateCategoryAsync(command.categoryId, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var category = await _unitOfWork.Categories.GetByIdAsync(command.categoryId, cancellationToken);
            if (category is null)
            {
                throw new KeyNotFoundException($"Category with Id: {command.categoryId} not found.");
            }

            return new CategoryDto(
                category.Id,
                category.Name
            );
        }
    }
}
