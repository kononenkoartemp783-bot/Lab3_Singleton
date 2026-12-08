using System;
using System.Windows.Forms;
using SalarySingletonLibrary;

namespace SalaryApp
{
    public partial class Form1 : Form
    {
        private readonly DbManager _dbManager;
        private readonly Logger _logger;
        private readonly DocumentSaver _documentSaver;

        public Form1()
        {
            InitializeComponent();
            _dbManager = DbManager.GetInstance();
            _logger = Logger.GetInstance();
            _documentSaver = DocumentSaver.GetInstance();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPosition.Text))
            {
                MessageBox.Show("Введіть ПІБ та посаду співробітника!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numWorkedDays.Value > numTotalDays.Value)
            {
                MessageBox.Show("Відпрацьованих днів не може бути більше, ніж робочих днів у місяці!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Employee emp = new Employee
            {
                FullName = txtName.Text.Trim(),
                Position = txtPosition.Text.Trim(),
                BaseRate = numRate.Value,
                TotalWorkingDays = (int)numTotalDays.Value,
                WorkedDays = (int)numWorkedDays.Value,
                Bonus = numBonus.Value
            };

            _dbManager.AddEmployee(emp);

            txtName.Clear();
            txtPosition.Clear();
            numBonus.Value = 0;

            rtbReport.Text = _dbManager.GenerateSalaryReport();
        }

        private void btnSaveReport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbReport.Text))
            {
                MessageBox.Show("Спочатку додайте хоча б одного співробітника!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fileName = $"SalaryReport_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            _documentSaver.SaveReport(fileName, rtbReport.Text);
            _logger.Log($"Користувач зберіг відомість у файл {fileName}.");

            MessageBox.Show($"Відомість успішно збережено у папку:\n{_documentSaver.StorageFolder}", "Збережено", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnOpenLogs_Click(object sender, EventArgs e)
        {
            _logger.Log("Відкрито друге вікно для перегляду логів та перевірки Singleton.");
            LogsForm logsForm = new LogsForm();
            logsForm.Show();
        }
    }
}