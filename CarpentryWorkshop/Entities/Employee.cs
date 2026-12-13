using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using WoodworkingWorkshop.Entities.Enums;

namespace WoodworkingWorkshop.Entities
{
    public class Employee
    {
        public Employee() { }

        [Key]
        public int Id { get; private set; }

        [Required]
        public string FirstName { get; private set; } = string.Empty;

        [Required]
        public string LastName { get; private set; } = string.Empty;

        public EmployeePost EmployeePost { get; private set; }

        // Навигационные свойства
        public ICollection<Order> Orders { get; private set; } = new List<Order>();
        public ICollection<MaterialUsage> MaterialUsages { get; private set; } = new List<MaterialUsage>();

        public string FullName => $"{LastName} {FirstName}"; // ФИО
        public string PostName => EmployeePost.ToString();  // Должность (превращает Enum в текст)

        public string DisplayName => $"{LastName} {FirstName}";
        public static Employee CreateEntity(int id, string first, string last, EmployeePost post)
        {
            return new Employee
            {
                Id = id,
                FirstName = first ?? string.Empty,
                LastName = last ?? string.Empty,
                EmployeePost = post
            };
        }
    }
}