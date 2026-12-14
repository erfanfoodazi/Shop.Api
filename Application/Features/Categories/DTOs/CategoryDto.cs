using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Features.Products.DTOs;

namespace Application.Features.Categories.DTOs
{
    public record CategoryDto
    (
        int Id,
        string Name
    );
}