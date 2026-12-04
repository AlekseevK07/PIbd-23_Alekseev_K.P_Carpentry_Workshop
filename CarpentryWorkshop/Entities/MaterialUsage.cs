using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace WoodworkingWorkshop.Entities
{
    public class MaterialUsage
    {
        public MaterialUsage() { }

        [Key]
        public int Id { get; private set; }

        [ForeignKey("Employee")]
        public int EmployeeId { get; private set; }
        public Employee Employee { get; private set; }

        public DateTime UsageDate { get; private set; }

        // Связь многие-ко-многим через MaterialUsageItem
        public ICollection<MaterialUsageItem> MaterialUsageItems { get; internal set; } = new List<MaterialUsageItem>();

        public string MaterialsSummary
        {
            get
            {
                if (MaterialUsageItems == null || !MaterialUsageItems.Any())
                    return "Нет материалов";

                return string.Join(", ", MaterialUsageItems.Select(item =>
                    $"{item.Material?.Name ?? "Материал"} - {item.Count}"));
            }
        }
        public string EmployeeFullName => Employee != null? $"{Employee.FullName} ({Employee.PostName})": "Не указан";
        public static MaterialUsage CreateOperation(int id, int employeeId, IEnumerable<MaterialUsageItem> items)
        {
            return new MaterialUsage
            {
                Id = id,
                EmployeeId = employeeId,
                UsageDate = DateTime.Now,
                MaterialUsageItems = items.ToList()
            };
        }
    }
}