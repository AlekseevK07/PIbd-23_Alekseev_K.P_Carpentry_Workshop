using System;
using System.Windows.Forms;
using Unity;
using WoodworkingWorkshop.Reports;

namespace WoodworkingWorkshop.Forms
{
    public partial class FormDirectoryReport : Form
    {
        private readonly IUnityContainer _container;

        public FormDirectoryReport(IUnityContainer container)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        private void buttonBuild_Click(object sender, EventArgs e)
        {
            try
            {
                if (!checkBoxMaterials.Checked && !checkBoxProducts.Checked && !checkBoxEmployees.Checked)
                    throw new Exception("Не выбран ни один справочник");

                var sfd = new SaveFileDialog { Filter = "Word Files | *.docx" };
                if (sfd.ShowDialog() != DialogResult.OK) return;

                if (_container.Resolve<DocReport>().CreateDoc(sfd.FileName,
                    checkBoxMaterials.Checked,
                    checkBoxProducts.Checked,
                    checkBoxEmployees.Checked))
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