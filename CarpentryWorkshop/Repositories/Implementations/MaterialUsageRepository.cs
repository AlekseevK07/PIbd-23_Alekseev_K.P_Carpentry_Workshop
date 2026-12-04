using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WoodworkingWorkshop.Data;
using WoodworkingWorkshop.Entities;

namespace WoodworkingWorkshop.Repositories.Implementations
{
    internal class MaterialUsageRepository : IMaterialUsageRepository
    {
        private readonly DataContext _context;
        private readonly ILogger<MaterialUsageRepository> _logger;

        public MaterialUsageRepository(DataContext context, ILogger<MaterialUsageRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<MaterialUsage> ReadMaterialUsages(DateTime? dateForm = null, DateTime? dateTo = null, int? employeeId = null, int? materialId = null)
        {
            var query = _context.MaterialUsages
                .Include(mu => mu.Employee)                    // <-- Загружаем сотрудника
                .Include(mu => mu.MaterialUsageItems)          // <-- Загружаем список материалов
                    .ThenInclude(item => item.Material)        // <-- И сами материалы (названия)
                .AsQueryable();

            if (dateForm.HasValue) query = query.Where(m => m.UsageDate >= dateForm.Value);
            if (dateTo.HasValue) query = query.Where(m => m.UsageDate <= dateTo.Value);
            if (employeeId.HasValue) query = query.Where(m => m.EmployeeId == employeeId.Value);

            return query.ToList();
        }

        public void CreateMaterialUsage(MaterialUsage materialUsage)
        {
            _context.MaterialUsages.Add(materialUsage);
            _context.SaveChanges();
        }

        public void DeleteMaterialUsage(int id)
        {
            var usage = _context.MaterialUsages
                .Include(m => m.MaterialUsageItems)
                .FirstOrDefault(m => m.Id == id);

            if (usage != null)
            {
                _context.MaterialUsages.Remove(usage);
                _context.SaveChanges();
            }
        }
    }
}