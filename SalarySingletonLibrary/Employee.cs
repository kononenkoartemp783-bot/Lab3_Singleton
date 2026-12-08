namespace SalarySingletonLibrary
{
    public class Employee
    {
        public string FullName { get; set; }
        public string Position { get; set; }
        public decimal BaseRate { get; set; }
        public int WorkedDays { get; set; }
        public int TotalWorkingDays { get; set; }
        public decimal Bonus { get; set; }

        public decimal CalculateGrossSalary()
        {
            if (TotalWorkingDays <= 0) return 0;
            decimal ratePart = (BaseRate / TotalWorkingDays) * WorkedDays;
            return System.Math.Round(ratePart + Bonus, 2);
        }

        public decimal CalculateNetSalary()
        {
            decimal gross = CalculateGrossSalary();
            // Податки: 18% ПДФО + 5% військовий збір = 23%
            decimal taxes = gross * 0.23m;
            return System.Math.Round(gross - taxes, 2);
        }

        public override string ToString()
        {
            return $"{FullName} ({Position}) - Ставка: {BaseRate} грн, Відпрацьовано: {WorkedDays}/{TotalWorkingDays} дн.";
        }
    }
}