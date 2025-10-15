using Employee_Linq_AggregationFunctions.Models;

namespace Employee_Linq_AggregationFunctions.Repository
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllEmployeesAsync();
    }

}
