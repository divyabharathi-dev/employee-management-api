using MinimalAPI.Model;

namespace MinimalAPI.Repositories
{
    public interface IEmployeeRepository
    {
        Task<EmployeeModel> GetEmployee(int id);
        Task<EmployeeModel> AddEmployee(EmployeeModel employee);
        Task<EmployeeModel?> UpdateEmployee(int id, EmployeeModel employee);
        Task<bool> DeleteEmployee(int id);

    }
}
