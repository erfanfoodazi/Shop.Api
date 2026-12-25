using System;
using System.Collections.Generic;

namespace Domain.Models
{
    public class User
    {
        public int Id { get; private set; }

        public string UserName { get; private set; } = string.Empty;

        public string Email { get; private set; } = string.Empty;

        public DateTime CreatedAt { get; private set; }

        public bool IsActive { get; private set; }

        private User() { }

        public User(
            string userName,
            string email)
        {
            if (string.IsNullOrWhiteSpace(userName))
                throw new ArgumentException("User name cannot be empty.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty.");

            UserName = userName.Trim();
            Email = email.Trim();
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
        }

        public void ChangeUserName(string newUserName)
        {
            if (string.IsNullOrWhiteSpace(newUserName))
                throw new ArgumentException("User name cannot be empty.");

            UserName = newUserName.Trim();
        }

        public void ChangeEmail(string newEmail)
        {
            if (string.IsNullOrWhiteSpace(newEmail))
                throw new ArgumentException("Email cannot be empty.");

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
