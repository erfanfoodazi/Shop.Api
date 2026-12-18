using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Categories.DTOs;
using Application.Exceptions;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Domain.Models;
using MediatR;

namespace Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CategoryDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        public CreateCategoryCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<CategoryDto> Handle(CreateCategoryCommand command, CancellationToken cancellationToken)
        {
            var checkExistCategory = await _unitOfWork.Categories.ExistsByNameAsync(command.Name.Trim(), cancellationToken);
            if (checkExistCategory)
            {
                throw new ConflictException(
                $"Category with name '{command.Name}' already exists."
                );
            }
            var newCategory = new Category(command.Name);

            await _unitOfWork.Categories.AddAsync(newCategory, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new CategoryDto(
                newCategory.Id,
                newCategory.Name
            );

        }
    }
}