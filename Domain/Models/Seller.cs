using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Seller
    {
        public int Id { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public string Email { get; private set; } = string.Empty;

        public bool IsActive { get; private set; }

        private Seller() { }

        public Seller(
            string name,
            string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Seller name cannot be empty.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Seller email cannot be empty.");

            Name = name.Trim();
            Email = email.Trim();
            IsActive = true;
        }

        public void ChangeName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Seller name cannot be empty.");

            Name = newName.Trim();
        }

        public void ChangeEmail(string newEmail)
        {
            if (string.IsNullOrWhiteSpace(newEmail))
                throw new ArgumentException("Seller email cannot be empty.");

            Email = newEmail.Trim();
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
