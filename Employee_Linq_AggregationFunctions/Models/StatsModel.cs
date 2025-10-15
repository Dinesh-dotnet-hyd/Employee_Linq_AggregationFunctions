namespace Employee_Linq_AggregationFunctions.Models
{
    // Models/EmployeeStatsViewModel.cs
    public class DepartmentStats
    {
        public string Department { get; set; }
        public int EmployeeCount { get; set; }
        public decimal AverageSalary { get; set; }
        public decimal MinSalary { get; set; }
        public decimal MaxSalary { get; set; }
    }

    public class EmployeeStatsViewModel
    {
        public int TotalEmployees { get; set; }
        public decimal TotalSalary { get; set; }
        public decimal AverageSalary { get; set; }
        public int MinAge { get; set; }
        public int MaxAge { get; set; }
        public List<DepartmentStats> DepartmentStats { get; set; }
    }

}
