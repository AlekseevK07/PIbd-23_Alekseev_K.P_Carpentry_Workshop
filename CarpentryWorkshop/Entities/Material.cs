using System.ComponentModel.DataAnnotations; 
using WoodworkingWorkshop.Entities.Enums;

namespace WoodworkingWorkshop.Entities
{
    public class Material
    {
        public Material() { } 

        [Key] 
        public int Id { get; private set; }

        [Required] 
        public string Name { get; private set; } = string.Empty;

        public MaterialType MaterialType { get; private set; }
        public double QuantityInStock { get; private set; }

        public static Material CreateEntity(int id, string name, MaterialType type, double qty)
        {
            return new Material
            {
                Id = id,
                Name = name ?? string.Empty,
                MaterialType = type,
                QuantityInStock = qty
            };
        }

        public void DecreaseStock(double amount)
        {
            if (amount < 0)
                throw new Exception("Нельзя списать отрицательное количество");

            if (QuantityInStock < amount)
                throw new Exception($"Недостаточно материала '{Name}'. Остаток: {QuantityInStock}, требуется: {amount}");

            // Используем reflection для установки приватного свойства
            var prop = GetType().GetProperty(nameof(QuantityInStock));
            prop?.SetValue(this, QuantityInStock - amount);
        }

    }
}