using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WoodworkingWorkshop.Data;
using WoodworkingWorkshop.Entities;
using WoodworkingWorkshop.Entities.Enums;

namespace WoodworkingWorkshop.Repositories.Implementations
{
    public class MaterialRepository : IMaterialRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<MaterialRepository> _logger;

        public MaterialRepository(DataContext context, ILogger<MaterialRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Material> ReadMaterials()
        {
            _logger.LogInformation("Получение всех материалов");
            
            _context.ChangeTracker.Clear();
            return _context.Materials.AsNoTracking().ToList();
        }

        public Material ReadMaterialById(int id)
        {
            return _context.Materials.FirstOrDefault(m => m.Id == id);
        }

        public void CreateMaterial(Material material)
        {
            _logger.LogInformation("Добавление материала");
            _context.Materials.Add(material);
            _context.SaveChanges();
        }

        public void UpdateMaterial(Material material)
        {
            var existing = _context.Materials.Find(material.Id);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(material);
                _context.SaveChanges();
            }
        }

        public void DeleteMaterial(int id)
        {
            var material = _context.Materials.Find(id);
            if (material != null)
            {
                _context.Materials.Remove(material);
                _context.SaveChanges();
            }
        }
    }
}