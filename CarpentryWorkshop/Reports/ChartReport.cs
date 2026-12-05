using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using WoodworkingWorkshop.Data;

namespace WoodworkingWorkshop.Reports
{
    public class ChartReport
    {
        private readonly ILogger<ChartReport> _logger;
        private readonly Func<DataContext> _contextFactory;

        public ChartReport(ILogger<ChartReport> logger, Func<DataContext> contextFactory)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public bool CreateChart(string filePath, DateTime date)
        {
            try
            {
                using var context = _contextFactory();

                var materialUsages = context.MaterialUsages
                    .Where(mu => mu.UsageDate.Date == date.Date)
                    .Include(mu => mu.MaterialUsageItems)
                        .ThenInclude(mui => mui.Material)
                    .ToList();

                if (materialUsages.Count == 0)
                {
                    _logger.LogWarning("Нет данных для отчета на выбранную дату");
                    return false;
                }

                var chartData = materialUsages
                    .SelectMany(mu => mu.MaterialUsageItems)
                    .GroupBy(mui => mui.Material?.Name ?? "Неизвестно")
                    .Select(g => (Caption: g.Key, Value: (double)g.Sum(mui => mui.Count)))
                    .ToList();

                var builder = new PdfBuilder(filePath)
                    .AddHeader($"Отчет по расходу материалов за {date:dd.MM.yyyy}")
                    .AddPieChart("Расход материалов", chartData);

                builder.Build();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при формировании PDF");
                return false;
            }
        }
    }
}