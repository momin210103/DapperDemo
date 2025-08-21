namespace DapperDemo.Models
{
    public class Employees
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public Decimal Salary { get; set; }

        //Forgein key
        public int DepartmentId { get; set; }
    }
}
