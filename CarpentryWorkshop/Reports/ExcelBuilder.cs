using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WoodworkingWorkshop.Reports
{
    public class ExcelBuilder
    {
        private readonly string _filePath;
        private readonly SheetData _sheetData;
        private readonly MergeCells _mergeCells;
        private readonly Columns _columns;
        private uint _rowIndex = 1;

        public ExcelBuilder(string filePath)
        {
            if (File.Exists(filePath)) File.Delete(filePath);
            _filePath = filePath;
            _sheetData = new SheetData();
            _mergeCells = new MergeCells();
            _columns = new Columns();
        }

        public ExcelBuilder AddHeader(string header, int startIndex, int count)
        {
            CreateCell(startIndex, _rowIndex, header, 1); // 1 = стиль жирного шрифта
            for (int i = startIndex + 1; i < startIndex + count; i++)
            {
                CreateCell(i, _rowIndex, "", 0);
            }

            _mergeCells.Append(new MergeCell()
            {
                Reference = new StringValue($"{GetExcelColumnName(startIndex)}{_rowIndex}:{GetExcelColumnName(startIndex + count - 1)}{_rowIndex}")
            });

            _rowIndex++;
            return this;
        }

        public ExcelBuilder AddParagraph(string text, int columnIndex)
        {
            CreateCell(columnIndex, _rowIndex++, text, 0);
            return this;
        }

        public ExcelBuilder AddTable(int[] columnsWidths, List<string[]> data)
        {
            if (columnsWidths == null || data == null || data.Count == 0) return this;

            // Задаем ширину колонок
            uint counter = 1;
            foreach (var width in columnsWidths)
            {
                _columns.Append(new Column { Min = counter, Max = counter, Width = width, CustomWidth = true });
                counter++;
            }

            // Заголовок таблицы (жирный + границы)
            for (var j = 0; j < data.First().Length; j++)
            {
                CreateCell(j, _rowIndex, data.First()[j], 2); // 2 = жирный с границами
            }
            _rowIndex++;

            // Данные (с границами)
            for (var i = 1; i < data.Count; i++)
            {
                for (var j = 0; j < data[i].Length; j++)
                {
                    CreateCell(j, _rowIndex, data[i][j], 3); // 3 = обычный с границами
                }
                _rowIndex++;
            }

            return this;
        }

        public void Build()
        {
            using var spreadsheetDocument = SpreadsheetDocument.Create(_filePath, SpreadsheetDocumentType.Workbook);
            var workbookPart = spreadsheetDocument.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            worksheetPart.Worksheet = new Worksheet();

            // Генерация стилей
            GenerateStyle(workbookPart);

            if (_columns.HasChildren) worksheetPart.Worksheet.Append(_columns);
            worksheetPart.Worksheet.Append(_sheetData);

            var sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild(new Sheets());
            sheets.Append(new Sheet()
            {
                Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Отчет"
            });

            if (_mergeCells.HasChildren)
            {
                worksheetPart.Worksheet.InsertAfter(_mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());
            }
        }

        private static void GenerateStyle(WorkbookPart workbookPart)
        {
            var workbookStylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            workbookStylesPart.Stylesheet = new Stylesheet();

            // 1. Шрифты (явно указываем, что это шрифты из OpenXml)
            var fonts = new Fonts() { Count = 2 };
            fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font(
                new DocumentFormat.OpenXml.Spreadsheet.FontSize { Val = 11 },
                new DocumentFormat.OpenXml.Spreadsheet.FontName { Val = "Calibri" })); // 0 - обычный

            fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font(
                new DocumentFormat.OpenXml.Spreadsheet.Bold(),
                new DocumentFormat.OpenXml.Spreadsheet.FontSize { Val = 11 },
                new DocumentFormat.OpenXml.Spreadsheet.FontName { Val = "Calibri" })); // 1 - жирный
            workbookStylesPart.Stylesheet.Append(fonts);

            // 2. Заливка
            var fills = new Fills() { Count = 1 };
            fills.Append(new Fill(new PatternFill { PatternType = PatternValues.None }));
            workbookStylesPart.Stylesheet.Append(fills);

            // 3. Границы (явно указываем Color)
            var borders = new Borders() { Count = 2 };
            borders.Append(new Border()); // 0 - без границ
            borders.Append(new Border( // 1 - с границами
                new LeftBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin },
                new RightBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin },
                new TopBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin },
                new BottomBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin }
            ));
            workbookStylesPart.Stylesheet.Append(borders);

            // 4. Форматы ячеек
            var cellFormats = new CellFormats() { Count = 4 };
            cellFormats.Append(new CellFormat { FontId = 0, FillId = 0, BorderId = 0 }); // 0 - обычный без границ
            cellFormats.Append(new CellFormat { FontId = 1, FillId = 0, BorderId = 0 }); // 1 - жирный без границ
            cellFormats.Append(new CellFormat { FontId = 1, FillId = 0, BorderId = 1 }); // 2 - жирный с границами
            cellFormats.Append(new CellFormat { FontId = 0, FillId = 0, BorderId = 1 }); // 3 - обычный с границами
            workbookStylesPart.Stylesheet.Append(cellFormats);
        }

        private void CreateCell(int columnIndex, uint rowIndex, string text, uint styleIndex)
        {
            var columnName = GetExcelColumnName(columnIndex);
            var cellReference = columnName + rowIndex;

            var row = _sheetData.Elements<Row>().FirstOrDefault(r => r.RowIndex == rowIndex);
            if (row == null)
            {
                row = new Row() { RowIndex = rowIndex };
                _sheetData.Append(row);
            }

            var newCell = new Cell() { CellReference = cellReference, DataType = CellValues.String, CellValue = new CellValue(text), StyleIndex = styleIndex };
            row.Append(newCell);
        }

        private static string GetExcelColumnName(int columnNumber)
        {
            string columnName = "";
            while (columnNumber > 0)
            {
                int modulo = (columnNumber - 1) % 26;
                columnName = Convert.ToChar('A' + modulo) + columnName;
                columnNumber = (columnNumber - modulo) / 26;
            }
            return columnName;
        }
    }
}