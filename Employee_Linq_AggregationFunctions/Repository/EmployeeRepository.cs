using Employee_Linq_AggregationFunctions.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_Linq_AggregationFunctions.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;
        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            return await _context.Employees.ToListAsync();
        }
    }
}

