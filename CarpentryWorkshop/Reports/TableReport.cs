using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WoodworkingWorkshop.Data;
using ClosedXML.Excel;

namespace WoodworkingWorkshop.Reports
{
    public class TableReport
    {
        private readonly DataContext _context;
        private readonly ILogger<TableReport> _logger;

        public TableReport(DataContext context, ILogger<TableReport> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ✅ Метод генерации Excel-отчёта по датам
        // ✅ Обновлённая сигнатура метода — добавлен employeeId
        public void GenerateExcelReport(DateTime dateFrom, DateTime dateTo, int employeeId, string filePath)
        {
            _logger.LogInformation($"Начало генерации Excel-отчёта: {dateFrom:dd.MM.yyyy} - {dateTo:dd.MM.yyyy}, сотрудник Id={employeeId}");

            // Запрос с фильтром по сотруднику
            var data = _context.Orders
                .Include(o => o.Product)
                .Include(o => o.Employee)
                .Where(o => o.EmployeeId == employeeId)  
                .Where(o => o.OrderDate >= dateFrom && o.OrderDate < dateTo.AddDays(1))
                .OrderBy(o => o.OrderDate)
                .Select(o => new
                {
                    OrderDate = o.OrderDate,
                    ProductName = o.Product.Name,
                    EmployeeName = o.Employee.LastName,
                    Quantity = o.Quantity
                })
                .ToList();

            if (data.Count == 0)
            {
                throw new Exception("Нет заказов у выбранного сотрудника за этот период");
            }

            // Создаём Excel-файл
            using var workbook = new XLWorkbook();
            var sheetName = "Отчёт_" + data.First().EmployeeName;
            
            if (sheetName.Length > 31) sheetName = sheetName.Substring(0, 31);
            var worksheet = workbook.Worksheets.Add(sheetName);

            // Заголовки
            worksheet.Cell(1, 1).Value = "Дата заказа";
            worksheet.Cell(1, 2).Value = "Продукция";
            worksheet.Cell(1, 3).Value = "Сотрудник";
            worksheet.Cell(1, 4).Value = "Количество";

            // Стиль заголовков
            worksheet.Range(1, 1, 1, 4).Style.Font.Bold = true;
            worksheet.Range(1, 1, 1, 4).Style.Fill.BackgroundColor = XLColor.LightGray;

            // Данные — каждый заказ отдельной строкой
            int row = 2;
            int totalQuantity = 0;  // ← переменная для суммы

            foreach (var order in data)
            {
                worksheet.Cell(row, 1).Value = order.OrderDate;
                worksheet.Cell(row, 1).Style.NumberFormat.Format = "dd.MM.yyyy";
                worksheet.Cell(row, 2).Value = order.ProductName;
                worksheet.Cell(row, 3).Value = order.EmployeeName;
                worksheet.Cell(row, 4).Value = order.Quantity;

                totalQuantity += order.Quantity;  // ← суммируем
                row++;
            }

            // ✅ ИТОГОВАЯ СТРОКА
            row++;  // пустая строка-разделитель
            worksheet.Cell(row, 1).Value = "ИТОГО:";
            worksheet.Cell(row, 1).Style.Font.Bold = true;
            worksheet.Cell(row, 1).Style.Fill.BackgroundColor = XLColor.LightGray;
            worksheet.Range(row, 2, row, 3).Merge();
            worksheet.Cell(row, 2).Style.Fill.BackgroundColor = XLColor.LightGray;
            worksheet.Cell(row, 4).Value = totalQuantity;
            worksheet.Cell(row, 4).Style.Font.Bold = true;
            worksheet.Cell(row, 4).Style.Fill.BackgroundColor = XLColor.LightGray;

            worksheet.Columns(1, 4).AdjustToContents();

            // Сохраняем файл
            workbook.SaveAs(filePath);

            _logger.LogInformation($"Excel-отчёт сохранён: {filePath}. Записей: {data.Count}");
        }

        // ✅ Метод для табличного отчёта (если используется в FormTableReport)
        public List<ProductReportItem> GenerateProductReport(int productId)
        {
            _logger.LogInformation($"Формирование отчёта по продукции Id={productId}");

            var query = _context.Orders
                .Include(o => o.Product)
                .Include(o => o.Employee)
                .AsQueryable();

            if (productId > 0)
                query = query.Where(o => o.ProductId == productId);

            var data = query
                .Select(o => new ProductReportItem
                {
                    ProductName = o.Product.Name,
                    OrderDate = o.OrderDate,
                    EmployeeName = o.Employee.LastName,
                    Quantity = o.Quantity
                })
                .OrderBy(o => o.OrderDate)
                .ToList();

            _logger.LogInformation($"Отчёт сформирован. Записей: {data.Count}");
            return data;
        }
    }

    public class ProductReportItem
    {
        public string ProductName { get; set; }
        public DateTime OrderDate { get; set; }
        public string EmployeeName { get; set; }
        public int Quantity { get; set; }
    }
}