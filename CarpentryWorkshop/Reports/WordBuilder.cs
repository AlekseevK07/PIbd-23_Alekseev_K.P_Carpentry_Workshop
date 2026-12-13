using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace WoodworkingWorkshop.Reports
{
    public class WordBuilder
    {
        private readonly string _filePath;
        private readonly Document _document;
        private readonly Body _body;

        public WordBuilder(string filePath)
        {
            if (File.Exists(filePath)) File.Delete(filePath);
            _filePath = filePath;
            _document = new Document();
            _body = _document.AppendChild(new Body());
        }

        public WordBuilder AddHeader(string header)
        {
            var paragraph = _body.AppendChild(new Paragraph());
            var run = paragraph.AppendChild(new Run());
            run.AppendChild(new RunProperties(new Bold())); // Жирный шрифт
            run.AppendChild(new Text(header));
            return this;
        }

        public WordBuilder AddParagraph(string text)
        {
            var paragraph = _body.AppendChild(new Paragraph());
            var run = paragraph.AppendChild(new Run());
            run.AppendChild(new Text(text));
            return this;
        }

        public WordBuilder AddTable(int[] widths, List<string[]> data)
        {
            var table = new Table();
            table.AppendChild(new TableProperties(
                new TableBorders(
                    new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single) },
                    new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single) },
                    new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single) },
                    new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single) },
                    new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single) },
                    new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single) }
                )
            ));

            // Заголовок таблицы (жирный)
            var trHeader = new TableRow();
            for (int j = 0; j < widths.Length; j++)
            {
                trHeader.AppendChild(new TableCell(
                    new Paragraph(new Run(new RunProperties(new Bold()), new Text(data.First()[j])))));
            }
            table.Append(trHeader);

            // Данные (LINQ Skip для пропуска заголовка)
            table.Append(data.Skip(1).Select(x =>
                new TableRow(x.Select(y => new TableCell(new Paragraph(new Run(new Text(y))))))));

            _body.Append(table);
            return this;
        }

        public void Build()
        {
            using var wordDocument = WordprocessingDocument.Create(_filePath, WordprocessingDocumentType.Document);
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = _document;
        }
    }
}