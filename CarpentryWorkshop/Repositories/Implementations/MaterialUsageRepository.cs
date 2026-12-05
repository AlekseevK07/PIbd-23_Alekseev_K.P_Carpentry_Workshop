using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WoodworkingWorkshop.Data;
using WoodworkingWorkshop.Entities;

namespace WoodworkingWorkshop.Repositories.Implementations
{
    public class MaterialUsageRepository : IMaterialUsageRepository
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
                .Include(mu => mu.Employee)
                .Include(mu => mu.MaterialUsageItems)
                    .ThenInclude(item => item.Material)
                .AsQueryable();

            if (dateForm.HasValue) query = query.Where(m => m.UsageDate >= dateForm.Value);
            if (dateTo.HasValue) query = query.Where(m => m.UsageDate <= dateTo.Value);
            if (employeeId.HasValue) query = query.Where(m => m.EmployeeId == employeeId.Value);

            _context.ChangeTracker.Clear();
            return query.AsNoTracking().ToList();
        }

       
        public void CreateMaterialUsage(MaterialUsage materialUsage)
        {
            _logger.LogInformation("Начало транзакции создания расхода материалов");

            
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                
                _context.MaterialUsages.Add(materialUsage);
                _context.SaveChanges();


                foreach (var item in materialUsage.MaterialUsageItems)
                {
                    // Обнуляем Id на всякий случай
                    if (item.Id != 0)
                    {
                        var prop = item.GetType().GetProperty(nameof(MaterialUsageItem.Id));
                        prop?.SetValue(item, 0);
                    }

                    // Отвязываем навигационные свойства
                    item.Material = null;
                    item.MaterialUsage = null;

                    item.MaterialUsageId = materialUsage.Id;
                    _context.MaterialUsageItems.Add(item);

                    var material = _context.Materials.Find(item.MaterialId);
                    if (material == null)
                        throw new Exception($"Материал с Id={item.MaterialId} не найден");

                    material.DecreaseStock(item.Count);
                }


                _context.SaveChanges();

                
                transaction.Commit();
                _logger.LogInformation("Транзакция успешно завершена (Commit). Расход материалов создан.");
            }
            catch (Exception ex)
            {
                
                transaction.Rollback();
                _logger.LogError(ex, "Транзакция отменена (Rollback). Причина: " + ex.Message);
                throw; 
            }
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