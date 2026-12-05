using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using WoodworkingWorkshop.Data;

namespace WoodworkingWorkshop.Reports
{
    public class TableReport
    {
        private readonly ILogger<TableReport> _logger;
        private readonly Func<DataContext> _contextFactory;

        public TableReport(ILogger<TableReport> logger, Func<DataContext> contextFactory)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public bool CreateTable(string filePath, DateTime startDate, DateTime endDate)
        {
            try
            {
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Отчет по заказам");

                // 1. ЗАГОЛОВОК
                var titleCell = worksheet.Cell(1, 1);
                titleCell.Value = $"Отчет по заказам с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}";
                titleCell.Style.Font.Bold = true;
                titleCell.Style.Font.FontSize = 14;
                titleCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Range(1, 1, 1, 5).Merge();

                // 2. ШАПКА ТАБЛИЦЫ
                var headers = new[] { "№", "Продукция", "Сотрудник", "Дата заказа", "Количество" };
                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = worksheet.Cell(3, i + 1);
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(68, 114, 196);
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                // 3. ДАННЫЕ ИЗ БД
                int row = 4;
                int totalQuantity = 0;

                using var context = _contextFactory();

                var orders = context.Orders
                    .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
                    .Include(o => o.Product)
                    .Include(o => o.Employee)
                    .OrderBy(o => o.OrderDate)
                    .ToList();

                foreach (var order in orders)
                {
                    worksheet.Cell(row, 1).Value = row - 3;
                    worksheet.Cell(row, 2).Value = order.ProductName;
                    worksheet.Cell(row, 3).Value = order.EmployeeName;
                    worksheet.Cell(row, 4).Value = order.OrderDate;
                    worksheet.Cell(row, 4).Style.NumberFormat.Format = "dd.MM.yyyy";
                    worksheet.Cell(row, 5).Value = order.Quantity;

                    // Границы строки
                    for (int i = 1; i <= 5; i++)
                        worksheet.Cell(row, i).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    totalQuantity += order.Quantity;
                    row++;
                }

                // Если данных нет
                if (orders.Count == 0)
                {
                    worksheet.Cell(row, 1).Value = "Нет данных за выбранный период";
                    worksheet.Cell(row, 1).Style.Font.Italic = true;
                    worksheet.Cell(row, 1).Style.Font.FontColor = XLColor.Red;
                    worksheet.Range(row, 1, row, 5).Merge();
                }
                else
                {
                    // 4. СТРОКА ИТОГО
                    row++;
                    worksheet.Cell(row, 4).Value = "ИТОГО:";
                    worksheet.Cell(row, 4).Style.Font.Bold = true;
                    worksheet.Cell(row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                    worksheet.Cell(row, 5).FormulaA1 = $"=SUM(E4:E{row - 2})";
                    worksheet.Cell(row, 5).Style.Font.Bold = true;
                    worksheet.Cell(row, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                // 5. АВТОПОДБОР ШИРИНЫ
                worksheet.Columns().AdjustToContents();

                foreach (var col in worksheet.Columns())
                {
                    if (col.Width < 10) col.Width = 10;
                    if (col.Width > 40) col.Width = 40;
                }

                worksheet.SheetView.FreezeRows(3);

                workbook.SaveAs(filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании Excel-отчета");
                return false;
            }
        }
    }
}