using System.Collections.Generic;
using System.Text;

namespace SalarySingletonLibrary
{
    public class DbManager
    {
        private static DbManager _instance;
        private static readonly object _lock = new object();

        // Посилання на Logger за умовою завдання
        private readonly Logger _logger;
        private readonly List<Employee> _employees;

        private DbManager()
        {
            _logger = Logger.GetInstance();
            _employees = new List<Employee>();
            _logger.Log("Ініціалізовано підключення до бази даних співробітників (DbManager).");
        }

        public static DbManager GetInstance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new DbManager();
                    }
                }
            }
            return _instance;
        }

        public void AddEmployee(Employee emp)
        {
            _employees.Add(emp);
            _logger.Log($"Додано співробітника: {emp.FullName}, посада: {emp.Position}, ставка: {emp.BaseRate} грн.");
        }

        public List<Employee> GetEmployees()
        {
            _logger.Log("Виконано запит на отримання списку співробітників з БД.");
            return _employees;
        }

        public string GenerateSalaryReport()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("ВІДОМІСТЬ НАРАХУВАННЯ ЗАРОБІТНОЇ ПЛАТИ");
            sb.AppendLine(new string('-', 50));

            decimal totalNet = 0;

            foreach (var emp in _employees)
            {
                decimal gross = emp.CalculateGrossSalary();
                decimal net = emp.CalculateNetSalary();
                totalNet += net;

                sb.AppendLine($"{emp.FullName} ({emp.Position})");
                sb.AppendLine($"  Оклад: {emp.BaseRate} грн | Відпрацьовано: {emp.WorkedDays} з {emp.TotalWorkingDays} дн. | Премія: {emp.Bonus} грн");
                sb.AppendLine($"  Нараховано (брутто): {gross} грн | До виплати (після податків): {net} грн");
                sb.AppendLine();
            }

            sb.AppendLine(new string('-', 50));
            sb.AppendLine($"Загальна сума до виплати по підприємству: {totalNet} грн");

            _logger.Log("Сформовано розрахункову відомість по заробітній платі.");
            return sb.ToString();
        }
    }
}