using Microsoft.EntityFrameworkCore;//allows c# app to work with DB using c# objects and LINQ
using MinimalAPI.Model;

namespace MinimalAPI.Data

{
    public class EmployeeDbContext :DbContext //creates communication between c# and database
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options) { }
        public DbSet<EmployeeModel> employee {  get; set; }
        public DbSet<DepartmentModel> department {  get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)//Fluent API - configure EF Core entities and relationship using C# code                                                                 //inside OnModelCreating
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<EmployeeModel>().HasOne(e => e.Department).WithMany(d => d.employee).HasForeignKey(e => e.DepartmentId);
            //Configuring EmployeeModel // one employee has one department// one department has many employees // foreignkey
        }
    }
}
