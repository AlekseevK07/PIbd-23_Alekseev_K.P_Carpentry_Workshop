using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Unity;
using WoodworkingWorkshop.Data;
using WoodworkingWorkshop.Entities;
using WoodworkingWorkshop.Reports;
using Microsoft.Extensions.Logging;

namespace WoodworkingWorkshop.Forms
{
    public partial class FormTableReport : Form
    {
        private readonly IUnityContainer _container;
        private readonly ILogger<FormTableReport> _logger;
        private readonly TableReport _report;

        private DateTimePicker dateTimeFrom;
        private DateTimePicker dateTimeTo;
        private ComboBox comboBoxEmployee;  // ← НОВОЕ
        private TextBox textBoxPath;
        private Button buttonBrowse;
        private Button buttonGenerate;
        private Label labelFrom;
        private Label labelTo;
        private Label labelEmployee;  // ← НОВОЕ
        private Label labelPath;
        private Label labelStatus;

        public FormTableReport(
            IUnityContainer container,
            ILogger<FormTableReport> logger,
            TableReport report)
        {
            InitializeComponent();
            _container = container ?? throw new ArgumentNullException(nameof(container));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _report = report ?? throw new ArgumentNullException(nameof(report));

            dateTimeFrom.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dateTimeTo.Value = DateTime.Now;

            LoadEmployees();  // ← Загружаем сотрудников
        }

        private void InitializeComponent()
        {
            labelFrom = new Label();
            labelTo = new Label();
            labelEmployee = new Label();  // ← НОВОЕ
            labelPath = new Label();
            labelStatus = new Label();
            dateTimeFrom = new DateTimePicker();
            dateTimeTo = new DateTimePicker();
            comboBoxEmployee = new ComboBox();  // ← НОВОЕ
            textBoxPath = new TextBox();
            buttonBrowse = new Button();
            buttonGenerate = new Button();

            SuspendLayout();

            // labelFrom
            labelFrom.AutoSize = true;
            labelFrom.Location = new System.Drawing.Point(20, 20);
            labelFrom.Text = "Дата с:";

            dateTimeFrom.Format = DateTimePickerFormat.Short;
            dateTimeFrom.Location = new System.Drawing.Point(100, 17);
            dateTimeFrom.Size = new System.Drawing.Size(120, 23);

            // labelTo
            labelTo.AutoSize = true;
            labelTo.Location = new System.Drawing.Point(20, 55);
            labelTo.Text = "Дата по:";

            dateTimeTo.Format = DateTimePickerFormat.Short;
            dateTimeTo.Location = new System.Drawing.Point(100, 52);
            dateTimeTo.Size = new System.Drawing.Size(120, 23);

            // ✅ НОВОЕ: labelEmployee и comboBoxEmployee
            labelEmployee.AutoSize = true;
            labelEmployee.Location = new System.Drawing.Point(20, 90);
            labelEmployee.Text = "Сотрудник:";

            comboBoxEmployee.Location = new System.Drawing.Point(100, 87);
            comboBoxEmployee.Size = new System.Drawing.Size(200, 23);
            comboBoxEmployee.DropDownStyle = ComboBoxStyle.DropDownList;

            // labelPath
            labelPath.AutoSize = true;
            labelPath.Location = new System.Drawing.Point(20, 125);
            labelPath.Text = "Файл:";

            textBoxPath.Location = new System.Drawing.Point(100, 122);
            textBoxPath.Size = new System.Drawing.Size(250, 23);
            textBoxPath.ReadOnly = true;
            textBoxPath.Text = "Файл не выбран";

            buttonBrowse.Location = new System.Drawing.Point(360, 120);
            buttonBrowse.Size = new System.Drawing.Size(40, 27);
            buttonBrowse.Text = "...";
            buttonBrowse.Click += buttonBrowse_Click;

            buttonGenerate.Location = new System.Drawing.Point(100, 165);
            buttonGenerate.Size = new System.Drawing.Size(150, 30);
            buttonGenerate.Text = "Сформировать";
            buttonGenerate.Click += buttonGenerate_Click;

            labelStatus.AutoSize = true;
            labelStatus.Location = new System.Drawing.Point(20, 215);
            labelStatus.Text = "";
            labelStatus.ForeColor = System.Drawing.Color.Green;

            ClientSize = new System.Drawing.Size(430, 260);
            Controls.Add(labelStatus);
            Controls.Add(buttonGenerate);
            Controls.Add(buttonBrowse);
            Controls.Add(textBoxPath);
            Controls.Add(labelPath);
            Controls.Add(comboBoxEmployee);  // ← НОВОЕ
            Controls.Add(labelEmployee);     // ← НОВОЕ
            Controls.Add(dateTimeTo);
            Controls.Add(labelTo);
            Controls.Add(dateTimeFrom);
            Controls.Add(labelFrom);
            Name = "FormTableReport";
            Text = "Табличный отчёт Excel";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            ResumeLayout(false);
            PerformLayout();
        }

        // ✅ НОВОЕ: Загрузка сотрудников в ComboBox
        private void LoadEmployees()
        {
            using var context = _container.Resolve<DataContext>();
            var employees = context.Employees.ToList();

            comboBoxEmployee.DataSource = employees;
            comboBoxEmployee.DisplayMember = "LastName";  // Показываем фамилию
            comboBoxEmployee.ValueMember = "Id";          // Используем Id как значение
        }

        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog();
            dialog.Filter = "Excel файлы|*.xlsx|Все файлы|*.*";
            dialog.DefaultExt = "xlsx";
            dialog.FileName = $"Отчёт_{DateTime.Now:yyyyMMdd}.xlsx";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                textBoxPath.Text = dialog.FileName;
                labelStatus.Text = "";
            }
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxEmployee.SelectedValue == null)
                {
                    MessageBox.Show("Выберите сотрудника", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(textBoxPath.Text) || textBoxPath.Text == "Файл не выбран")
                {
                    MessageBox.Show("Выберите путь для сохранения файла", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime dateFrom = dateTimeFrom.Value.Date;
                DateTime dateTo = dateTimeTo.Value.Date;
                int employeeId = (int)comboBoxEmployee.SelectedValue;  // ← Получаем Id сотрудника
                var employee = comboBoxEmployee.SelectedItem as Employee;

                if (dateFrom > dateTo)
                {
                    MessageBox.Show("Дата начала не может быть позже даты окончания", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _logger.LogInformation($"Формирование отчёта для сотрудника: {employee?.LastName} (Id={employeeId})");

                // ✅ Передаём employeeId в метод отчёта
                _report.GenerateExcelReport(dateFrom, dateTo, employeeId, textBoxPath.Text);

                labelStatus.Text = "✓ Отчёт успешно сформирован!";
                labelStatus.ForeColor = System.Drawing.Color.Green;

                _logger.LogInformation($"Отчёт сохранён: {textBoxPath.Text}");
            }
            catch (Exception ex)
            {
                labelStatus.Text = "✗ Ошибка: " + ex.Message;
                labelStatus.ForeColor = System.Drawing.Color.Red;
                _logger.LogError(ex, "Ошибка при формировании отчёта");
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}