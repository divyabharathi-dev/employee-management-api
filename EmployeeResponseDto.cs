using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace MinimalAPI
{
    public class EmployeeResponseDto
    {
        public int Id { get; set; }
        public string EmpName { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

    }
}
