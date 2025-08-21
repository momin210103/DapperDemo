namespace DapperDemo.Models
{
    public class Departments
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }

        public List<Employees> Employee { get; set; } = new List<Employees>();
    }
}
