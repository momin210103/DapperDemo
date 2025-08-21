using Dapper;
using DapperDemo.Models;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace DapperDemo.Repository
{
    public class DepartmentRepository: IDepartmentRepositories
    {
        private readonly IConfiguration _configuration;

        public DepartmentRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public Task Add()
        {
            throw new NotImplementedException();
        }

        public Task Delete()
        {
            throw new NotImplementedException();
        }

        public async Task<List<Departments>> GetAllDepartment()
        {
            var connection = GetConnection();

            var department = await connection.QueryAsync<Departments>("Select * From Departments");
            return department.ToList();

        }

        public async Task<Departments> GetById(int Id)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var department = await connection.QueryFirstOrDefaultAsync<Departments>("Select * From Departments Where DepartmentId = @Id", new { Id = Id });
                return department;
            }
            
        }

        public Task Update()
        {
            throw new NotImplementedException();
        }
        private SqlConnection GetConnection()
        {
            return new SqlConnection(_configuration.GetConnectionString("Default"));

        }
    }
}
