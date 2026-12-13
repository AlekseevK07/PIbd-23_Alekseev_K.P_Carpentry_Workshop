using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace WoodworkingWorkshop.Entities
{
    public class Product
    {
        public Product() { }

        [Key]
        public int Id { get; private set; }

        [Required]
        public string Name { get; private set; } = string.Empty;

        public string Description { get; private set; } = string.Empty;

        // Навигационное свойство для связи с Order
        public ICollection<Order> Orders { get; private set; } = new List<Order>();
        public string DisplayName => Name;
        public static Product CreateEntity(int id, string name, string desc)
        {
            return new Product
            {
                Id = id,
                Name = name ?? string.Empty,
                Description = desc ?? string.Empty
            };
        }
    }
}