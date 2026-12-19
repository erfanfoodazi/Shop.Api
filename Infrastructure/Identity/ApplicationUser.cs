using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Models;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity
{

public class ApplicationUser : IdentityUser<int>
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Seller? Seller { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();

    public ICollection<Cart> Carts { get; set; } = new List<Cart>();
}
}