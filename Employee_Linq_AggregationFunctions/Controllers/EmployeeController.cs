using Employee_Linq_AggregationFunctions.Models;
using Employee_Linq_AggregationFunctions.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Linq_AggregationFunctions.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _repo;

        public EmployeesController(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("report")]
        public async Task<ActionResult<EmployeeStatsViewModel>> GetReport()
        {
            var employees = await _repo.GetAllEmployeesAsync();

            if (employees == null || employees.Count == 0)
                return NotFound("No employees found.");

            var report = new EmployeeStatsViewModel
            {
                TotalEmployees = employees.Count,
                TotalSalary = employees.Sum(e => e.Salary),
                AverageSalary = employees.Average(e => e.Salary),
                MinAge = employees.Min(e => e.Age),
                MaxAge = employees.Max(e => e.Age),
                DepartmentStats = employees
                    .GroupBy(e => e.Department)
                    .Select(g => new DepartmentStats
                    {
                        Department = g.Key,
                        EmployeeCount = g.Count(),
                        AverageSalary = g.Average(e => e.Salary),
                        MinSalary = g.Min(e => e.Salary),
                        MaxSalary = g.Max(e => e.Salary)
                    })
                    .ToList()
            };

            return Ok(report);
        }
    }
}

