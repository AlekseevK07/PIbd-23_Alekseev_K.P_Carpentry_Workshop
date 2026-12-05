using System;
using System.Windows.Forms;
using Unity;
using WoodworkingWorkshop.Reports;

namespace WoodworkingWorkshop.Forms
{
    public partial class FormTableReport : Form
    {
        private readonly IUnityContainer _container;

        public FormTableReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void buttonSelectFile_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog { Filter = "Excel Files | *.xlsx" };
            if (sfd.ShowDialog() == DialogResult.OK)
                textBoxFilePath.Text = sfd.FileName;
        }

        private void buttonBuild_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxFilePath.Text))
                    throw new Exception("Выберите путь для сохранения");

                if (dateTimePickerEnd.Value <= dateTimePickerStart.Value)
                    throw new Exception("Дата начала должна быть раньше даты окончания");

                if (_container.Resolve<TableReport>().CreateTable(
                    textBoxFilePath.Text,
                    dateTimePickerStart.Value,
                    dateTimePickerEnd.Value))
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