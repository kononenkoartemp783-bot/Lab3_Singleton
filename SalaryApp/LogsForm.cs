using System;
using System.Windows.Forms;
using SalarySingletonLibrary;

namespace SalaryApp
{
    public partial class LogsForm : Form
    {
        private readonly Logger _logger;
        private readonly DbManager _dbManager;
        private readonly DocumentSaver _saver;

        public LogsForm()
        {
            InitializeComponent();

            // Отримуємо ті самі екземпляри класів у другій формі
            _logger = Logger.GetInstance();
            _dbManager = DbManager.GetInstance();
            _saver = DocumentSaver.GetInstance();

            LoadData();
        }

        private void LoadData()
        {
            rtbLogs.Text = _logger.GetAllLogs();
            int count = _dbManager.GetEmployees().Count;
            lblCheckSingleton.Text = $"Записів у БД: {count} | HashCode DbManager: {_dbManager.GetHashCode()} | Logger: {_logger.GetHashCode()}";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            _logger.Log("Користувач оновив журнал логів у другій формі.");
            LoadData();
        }
    }
}