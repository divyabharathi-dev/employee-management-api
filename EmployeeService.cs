using MinimalAPI.Model;
using MinimalAPI.Data;
using Microsoft.EntityFrameworkCore;
using MinimalAPI.Repositories;

namespace MinimalAPI
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _repository;
        private readonly ILogger<EmployeeService> _logger;
        
        public EmployeeService(IEmployeeRepository repository, ILogger<EmployeeService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<EmployeeResponseDto> GetEmployee(int id) //Task represents a asynchronous operation.
        {
            var emp = await _repository.GetEmployee(id);
            if (emp == null)
            {
                return null;
            }
            return new EmployeeResponseDto
            {
                Id = emp.Id,
                EmpName = emp.EmpName,
                Email = emp.email,
                Gender = emp.Gender,
                DepartmentId = emp.DepartmentId,
                DepartmentName = emp.Department?.Name
            };
            //  return await _context.employee.Include(e=>e.Department).FirstOrDefaultAsync(e => e.Id == id); // EagerLoading- loading the main entity and                                                                                             //its related entity as part of the query.
        }

        public async Task<EmployeeModel> AddEmployee(EmployeeDto dto)
        {
            _logger.LogInformation("AddEmployee method - Starts:");
            var employee = new EmployeeModel
            {
                EmpName = dto.Name,
                Gender = dto.gender,
                email = dto.email,
                DepartmentId = dto.Id
            };
            _logger.LogInformation("AddEmployee method - Exists:");
            return await _repository.AddEmployee(employee);
        }
        public async Task<EmployeeModel> UpdateEmployee(int id, EmployeeDto dto)
        {
            _logger.LogInformation("UpdateEmployee method - Starts:");
            var employee = new EmployeeModel
            {
                EmpName = dto.Name,
                Gender = dto.gender,
                email = dto.email,
                DepartmentId = dto.Id
            };
            _logger.LogInformation("UpdateEmployee method - Ends:");
            return await _repository.UpdateEmployee(id,employee);
        }
        public async Task<bool> DeleteEmployee(int id)
        {
            _logger.LogInformation("DeleteEmployee method - Starts:");
            _logger.LogInformation("DeleteEmployee method - Ends:");
            return await _repository.DeleteEmployee(id);
        }
    };
 }
