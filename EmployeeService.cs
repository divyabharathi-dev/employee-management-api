using MinimalAPI;
using MinimalAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace MinimalAPI
{
    public class EmployeeService
    {
        private readonly EmployeeDbContext _context;
        private readonly ILogger<EmployeeService> _logger;
        
        public EmployeeService(EmployeeDbContext context,ILogger<EmployeeService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<EmployeeModel>> GetEmployee() //asynchronous
        {
            return await _context.employee.ToListAsync();
        }
        public async Task<EmployeeModel> GetEmployee(int id) //Task represents a asynchronous operation.
        {
            return await _context.employee.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<EmployeeModel> AddEmployee(EmployeeModel employee1)
        {
            _logger.LogInformation("AddEmployee method - Starts:");
            _context.employee.Add(employee1);
            await _context.SaveChangesAsync(); //save the changes from EF core to database aynchronously without blocking the thread
                                               //while waiting for the DB operation.
            _logger.LogInformation("AddEmployee method - Exists:");
            return employee1;
        }
        public async Task<EmployeeModel> UpdateEmployee(int id, EmployeeModel employee1)
        {
            _logger.LogInformation("UpdateEmployee method - Starts:");
            var emp = _context.employee.FirstOrDefault(e => e.Id == id);
            if (emp == null)
            {
                return null;
            }
            emp.EmpName = employee1.EmpName;
            emp.email = employee1.email;
            emp.Gender = employee1.Gender;
            await _context.SaveChangesAsync(); //await asynchronously wait for the operation to complete without blocking the thread.
            _logger.LogInformation("UpdateEmployee method - Ends:");
            return emp;
        }
        public async Task<bool> DeleteEmployee(int id)
        {
            _logger.LogInformation("DeleteEmployee method - Starts:");
            var emp = _context.employee.FirstOrDefault(e => e.Id == id);
            if (emp == null)
            {
                return false;
            }
            _context.employee.Remove(emp);
            await _context.SaveChangesAsync();
            _logger.LogInformation("DeleteEmployee method - Ends:");
            return true;
        }
    };
 }
