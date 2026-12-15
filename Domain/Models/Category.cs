using System.IO.Compression;

namespace Domain.Models
{
    public class Category
    {
        private const int MaxNameLength = 100;

        public int Id { get; private set; }

        public string Name { get; private set; } = string.Empty;
        public bool IsActive { get; private set; }

        public ICollection<Product> Products { get; private set; }
            = new List<Product>();

        private Category()
        {
        }

        public Category(string name)
        {
            Name = NormalizeName(name);
            IsActive = true;
        }

        public void Activate()
        {
            IsActive = true;
        }
        public void Deactivate()
        {
            IsActive = false;
        }
        public void ChangeName(string name)
        {
            var normalizedName = NormalizeName(name);

            if (string.Equals(
                normalizedName,
                Name,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "New category name cannot be the same as the current name."
                );
            }

            Name = normalizedName;
        }

        
        private static string NormalizeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Category name cannot be empty."
                );
            }

            var normalizedName = name.Trim();

            if (normalizedName.Length > MaxNameLength)
            {
                throw new ArgumentException(
                    $"Category name cannot exceed {MaxNameLength} characters."
                );
            }

            return normalizedName;
        }
    }
}