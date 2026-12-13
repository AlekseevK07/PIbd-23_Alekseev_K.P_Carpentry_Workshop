using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using System.Collections.Generic;
using System.Linq;

namespace WoodworkingWorkshop.Reports
{
    public class PdfBuilder
    {
        private readonly string _filePath;
        private readonly Document _document;

        public PdfBuilder(string filePath)
        {
            _filePath = filePath;
            _document = new Document();

            // Задаем шрифт по умолчанию для всего документа
            var normalStyle = _document.Styles["Normal"];
            if (normalStyle != null)
            {
                normalStyle.Font.Name = "Arial";
                normalStyle.Font.Size = 12;
            }

            // Создаем стиль для жирного заголовка
            var boldStyle = _document.Styles.AddStyle("NormalBold", "Normal");
            boldStyle.Font.Bold = true;
            boldStyle.Font.Size = 14;
        }

        public PdfBuilder AddHeader(string header)
        {
            _document.AddSection().AddParagraph(header, "NormalBold");
            return this;
        }

        public PdfBuilder AddPieChart(string title, List<(string Caption, double Value)> data)
        {
            if (data == null || data.Count == 0) return this;

            var chart = new Chart(ChartType.Pie2D);
            var series = chart.SeriesCollection.AddSeries();
            series.Add(data.Select(x => x.Value).ToArray());

            var xseries = chart.XValues.AddXSeries();
            xseries.Add(data.Select(x => x.Caption).ToArray());

            chart.DataLabel.Type = DataLabelType.Percent;
            chart.DataLabel.Position = DataLabelPosition.OutsideEnd;
            chart.Width = Unit.FromCentimeter(16);
            chart.Height = Unit.FromCentimeter(12);

            var titleParagraph = chart.TopArea.AddParagraph(title);
            titleParagraph.Format.Font.Name = "Arial";
            titleParagraph.Format.Font.Size = 14;
            titleParagraph.Format.Font.Bold = true;

            chart.TopArea.AddLegend();

            _document.LastSection.Add(chart);
            return this;
        }

        public void Build()
        {
            var renderer = new PdfDocumentRenderer(true) { Document = _document };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(_filePath);
        }
    }
}