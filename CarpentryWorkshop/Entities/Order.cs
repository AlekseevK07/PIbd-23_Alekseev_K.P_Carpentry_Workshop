using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace WoodworkingWorkshop.Entities
{
    public class Order
    {
        public Order() { }

        [Key]
        public int Id { get; private set; }

        [ForeignKey("Product")]
        public int ProductId { get; private set; }
        public Product Product { get; private set; }

        [ForeignKey("Employee")]
        public int EmployeeId { get; private set; }
        public Employee Employee { get; private set; }

        public DateTime OrderDate { get; private set; }
        public int Quantity { get; private set; }

        public string ProductName => Product?.Name ?? "Не указан";
        public string EmployeeName => Employee?.DisplayName ?? "Не указан";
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