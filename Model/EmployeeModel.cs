namespace MinimalAPI.Model
{
    public class EmployeeModel
    {
        public int Id { get; set; }
        public string? EmpName { get; set; }
        public string? email { get; set; }
        public string? Gender { get; set; }
        public int? DepartmentId { get; set; } //Foreign Key - References a row in another table.
        public DepartmentModel? Department { get; set; } //Navigation property- navigate between related entities in EF Core such as
                                                        //employee.department.Name
    }
}
