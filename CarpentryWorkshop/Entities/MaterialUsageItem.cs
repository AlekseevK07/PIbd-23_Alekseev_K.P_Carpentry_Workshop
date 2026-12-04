using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WoodworkingWorkshop.Entities
{
    public class MaterialUsageItem
    {
        public MaterialUsageItem() { }

        [Key]
        public int Id { get; internal set; }

        [ForeignKey("MaterialUsage")] // <-- Указываем EF, что это внешний ключ
        public int MaterialUsageId { get; internal set; }

        public MaterialUsage MaterialUsage { get; internal set; } // <-- ДОБАВИТЬ ЭТУ СТРОКУ

        [ForeignKey("Material")]
        public int MaterialId { get; internal set; }
        public Material Material { get; internal set; }

        public double Count { get; internal set; }

        
        public static MaterialUsageItem CreateElement(int id, int materialId, double count)
        {
            return new MaterialUsageItem
            {
                Id = id,
                MaterialId = materialId,
                Count = count
            };
        }
    }
}