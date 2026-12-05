using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace WoodworkingWorkshop.Reports
{
    public class DocReport
    {
        private readonly ILogger<DocReport> _logger;

        public DocReport(ILogger<DocReport> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool CreateDoc(string filePath, bool includeMaterials, bool includeProducts, bool includeEmployees)
        {
            try
            {
                using var document = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
                var mainPart = document.AddMainDocumentPart();
                mainPart.Document = new Document();
                var body = mainPart.Document.AppendChild(new Body());

                // Заголовок документа
                var title = new Paragraph(
                    new Run(new Text("Отчет по справочникам") { Space = SpaceProcessingModeValues.Preserve })
                );
                title.AppendChild(new ParagraphProperties(
                    new Justification { Val = JustificationValues.Center },
                    new ParagraphStyleId { Val = "Title" }
                ));
                body.Append(title);

                if (includeMaterials)
                    AddMaterialsTable(body);

                if (includeProducts)
                    AddProductsTable(body);

                if (includeEmployees)
                    AddEmployeesTable(body);

                mainPart.Document.Save();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании Word-отчета");
                return false;
            }
        }

        private void AddMaterialsTable(Body body)
        {
            body.Append(new Paragraph(new Run(new Text("Материалы") { Space = SpaceProcessingModeValues.Preserve })));

            var table = new Table();
            var tableProps = new TableProperties(
                new TableWidth { Type = TableWidthUnitValues.Auto },
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4 },
                    new BottomBorder { Val = BorderValues.Single, Size = 4 },
                    new LeftBorder { Val = BorderValues.Single, Size = 4 },
                    new RightBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }
                )
            );
            table.AppendChild(tableProps);

            var grid = new TableGrid(
                new GridColumn { Width = "2000" },
                new GridColumn { Width = "5000" },
                new GridColumn { Width = "2000" },
                new GridColumn { Width = "2000" }
            );
            table.AppendChild(grid);

            var headerRow = new TableRow();
            foreach (var header in new[] { "ID", "Название", "Ед. изм.", "Цена" })
            {
                var cell = new TableCell(new Paragraph(
                    new RunProperties(new Bold()), // Жирный шрифт через RunProperties
                    new Run(new Text(header) { Space = SpaceProcessingModeValues.Preserve })
                ));
                cell.Append(new TableCellProperties(
                    new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = "2000" },
                    new TableCellMargin( // Отступы ячейки
                        new TopMargin { Width = "50", Type = TableWidthUnitValues.Dxa },
                        new BottomMargin { Width = "50", Type = TableWidthUnitValues.Dxa },
                        new LeftMargin { Width = "100", Type = TableWidthUnitValues.Dxa },
                        new RightMargin { Width = "100", Type = TableWidthUnitValues.Dxa }
                    )
                ));
                headerRow.Append(cell);
            }
            table.Append(headerRow);

            // Пример данных (замени на реальные данные из БД)
            var sampleData = new List<(string Id, string Name, string Unit, string Price)>
            {
                ("1", "Доска дубовая", "шт.", "1500"),
                ("2", "Фанера 12мм", "лист", "2300"),
            };

            foreach (var item in sampleData)
            {
                var row = new TableRow();
                foreach (var text in new[] { item.Id, item.Name, item.Unit, item.Price })
                {
                    var cell = new TableCell(new Paragraph(
                        new Run(new Text(text) { Space = SpaceProcessingModeValues.Preserve })
                    ));
                    cell.Append(new TableCellProperties(
                        new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = "5000" },
                        new TableCellMargin(
                            new TopMargin { Width = "50", Type = TableWidthUnitValues.Dxa },
                            new BottomMargin { Width = "50", Type = TableWidthUnitValues.Dxa },
                            new LeftMargin { Width = "100", Type = TableWidthUnitValues.Dxa },
                            new RightMargin { Width = "100", Type = TableWidthUnitValues.Dxa }
                        )
                    ));
                    row.Append(cell);
                }
                table.Append(row);
            }

            body.Append(table);
            body.Append(new Paragraph());
        }

        private void AddProductsTable(Body body)
        {
            body.Append(new Paragraph(new Run(new Text("Продукция") { Space = SpaceProcessingModeValues.Preserve })));

            var table = new Table();
            table.AppendChild(new TableProperties(
                new TableWidth { Type = TableWidthUnitValues.Auto },
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4 },
                    new BottomBorder { Val = BorderValues.Single, Size = 4 },
                    new LeftBorder { Val = BorderValues.Single, Size = 4 },
                    new RightBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }
                )
            ));

            var grid = new TableGrid(
                new GridColumn { Width = "2000" },
                new GridColumn { Width = "6000" },
                new GridColumn { Width = "3000" }
            );
            table.AppendChild(grid);

            var headerRow = new TableRow();
            foreach (var header in new[] { "ID", "Название продукции", "Цена продажи" })
            {
                var cell = new TableCell(new Paragraph(
                    new RunProperties(new Bold()),
                    new Run(new Text(header) { Space = SpaceProcessingModeValues.Preserve })
                ));
                cell.Append(new TableCellProperties(
                    new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = "2000" },
                    new TableCellMargin(
                        new TopMargin { Width = "50", Type = TableWidthUnitValues.Dxa },
                        new BottomMargin { Width = "50", Type = TableWidthUnitValues.Dxa },
                        new LeftMargin { Width = "100", Type = TableWidthUnitValues.Dxa },
                        new RightMargin { Width = "100", Type = TableWidthUnitValues.Dxa }
                    )
                ));
                headerRow.Append(cell);
            }
            table.Append(headerRow);
            body.Append(table);
            body.Append(new Paragraph());
        }

        private void AddEmployeesTable(Body body)
        {
            body.Append(new Paragraph(new Run(new Text("Сотрудники") { Space = SpaceProcessingModeValues.Preserve })));

            var table = new Table();
            table.AppendChild(new TableProperties(
                new TableWidth { Type = TableWidthUnitValues.Auto },
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4 },
                    new BottomBorder { Val = BorderValues.Single, Size = 4 },
                    new LeftBorder { Val = BorderValues.Single, Size = 4 },
                    new RightBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }
                )
            ));

            var grid = new TableGrid(
                new GridColumn { Width = "2000" },
                new GridColumn { Width = "5000" },
                new GridColumn { Width = "4000" }
            );
            table.AppendChild(grid);

            var headerRow = new TableRow();
            foreach (var header in new[] { "ID", "ФИО", "Должность" })
            {
                var cell = new TableCell(new Paragraph(
                    new RunProperties(new Bold()),
                    new Run(new Text(header) { Space = SpaceProcessingModeValues.Preserve })
                ));
                cell.Append(new TableCellProperties(
                    new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = "2000" },
                    new TableCellMargin(
                        new TopMargin { Width = "50", Type = TableWidthUnitValues.Dxa },
                        new BottomMargin { Width = "50", Type = TableWidthUnitValues.Dxa },
                        new LeftMargin { Width = "100", Type = TableWidthUnitValues.Dxa },
                        new RightMargin { Width = "100", Type = TableWidthUnitValues.Dxa }
                    )
                ));
                headerRow.Append(cell);
            }
            table.Append(headerRow);
            body.Append(table);
            body.Append(new Paragraph());
        }
    }
}