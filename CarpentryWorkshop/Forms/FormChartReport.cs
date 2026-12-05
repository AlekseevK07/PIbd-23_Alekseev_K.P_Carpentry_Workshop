using System;
using System.IO;
using System.Windows.Forms;
using Unity;
using WoodworkingWorkshop.Reports;

namespace WoodworkingWorkshop.Forms
{
    public partial class FormChartReport : Form
    {
        private readonly IUnityContainer _container;
        private string _fileName = string.Empty;

        public FormChartReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void buttonSelectFile_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog { Filter = "Pdf Files | *.pdf" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                _fileName = sfd.FileName;
                labelFileName.Text = Path.GetFileName(_fileName);
            }
        }

        private void buttonBuild_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_fileName))
                    throw new Exception("Выберите путь для сохранения");

                if (_container.Resolve<ChartReport>().CreateChart(_fileName, dateTimePickerDate.Value))
                {
                    MessageBox.Show("Отчет сформирован", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Ошибка. Смотрите логи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}