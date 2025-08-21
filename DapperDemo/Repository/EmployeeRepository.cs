using Dapper;
using DapperDemo.DTO;
using DapperDemo.Models;
using System.Data.SqlClient;

namespace DapperDemo.Repository
{
    public class EmployeeRepository: IEmployeeRepositories
    {
        private readonly IConfiguration _configuration;

        public EmployeeRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async  Task AddAsync(Employees employee)
        {
            using var connection = GetConnection();
           await connection.ExecuteAsync("INSERT INTO Employees (Name,Email,Salary,DepartmentId) Values (@Name,@Email,@Salary,@DepartmentId)",employee);
            
        }

        public async Task DeleteAsync(int Id)
        {
            using var connection = GetConnection();
            await connection.ExecuteAsync("Delete From Employees Where EmployeeId = @Id",new { Id = Id });
            
        }

        public async Task<List<Employees>> GetAllAsync()
        {
            using var connection = GetConnection();
            var employee = await connection.QueryAsync<Employees>("Select * From Employees");
            return employee.ToList();
        }

        public async Task<Employees> GetByIdAsync(int Id)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var employee = await connection.QueryFirstOrDefaultAsync<Employees>("Select * From Employees Where EmployeeId = @Id", new { Id = Id });
                return employee;

            }
           
           
        }

        public async Task UpdateAsync(Employees employee)
        {
            using var connection = GetConnection();
            await connection.ExecuteAsync("Update Employees SET Name = @Name, Email = @Email, Salary = @Salary Where EmployeeId = @EmployeeId", employee);
        }

        public async Task<List<EmployeeDepartmentDto>> GetEmployeeWithDepartment()
        {
            var sql = @"SELECT e.EmployeeId, e.Name, d.DepartmentName
                FROM Employees e
                INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId";

            using (var connection = GetConnection())
            {
                var result = await connection.QueryAsync<EmployeeDepartmentDto>(sql);
                return result.ToList();
            }
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_configuration.GetConnectionString("Default"));

        }
    }
    
}
