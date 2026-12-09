namespace MinimalAPI.Model
{
    public class DepartmentModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<EmployeeModel> employee {  get; set; }= new List<EmployeeModel>(); //One to many relationship.
                                                                                              //Mentioned as collection(list)because
                                                                                              //One department has many employees.
    }
}
