using Microsoft.EntityFrameworkCore;//allows c# app to work with DB using c# objects and LINQ

namespace MinimalAPI.Data
{
    public class EmployeeDbContext :DbContext //creates communication between c# and database
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options) { }
        public DbSet<EmployeeModel> employee { get; set; }
    }
   
}
