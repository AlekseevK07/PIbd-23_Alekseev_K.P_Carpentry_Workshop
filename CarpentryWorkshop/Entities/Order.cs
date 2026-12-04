using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WoodworkingWorkshop.Entities
{
    public class Order
    {
        public Order() { }

        [Key]
        public int Id { get; internal set; }

        // Внешний ключ на Product
        [ForeignKey("Product")]
        public int ProductId { get; internal set; }

        // Навигационное свойство (ссылка на объект Product)
        public Product Product { get; internal set; } // <-- Вот это нужно

        // Внешний ключ на Employee
        [ForeignKey("Employee")]
        public int EmployeeId { get; internal set; }

        // Навигационное свойство (ссылка на объект Employee)
        public Employee Employee { get; internal set; } // <-- И это тоже

        public DateTime OrderDate { get; internal set; }
        public int Quantity { get; internal set; }

        // Свойства для красивого отображения в таблице
        public string ProductName => Product?.Name ?? "Не указан";
        public string EmployeeName => Employee != null ? $"{Employee.LastName} {Employee.FirstName}" : "Не указан";

        public static Order CreateOperation(int id, int productId, int employeeId, int quantity)
        {
            return new Order
            {
                Id = id,
                ProductId = productId,
                EmployeeId = employeeId,
                OrderDate = DateTime.Now,
                Quantity = quantity
            };
        }
    }
}