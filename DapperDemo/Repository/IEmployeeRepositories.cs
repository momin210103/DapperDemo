using DapperDemo.DTO;
using DapperDemo.Models;

namespace DapperDemo.Repository
{
    public interface IEmployeeRepositories
    {
        Task<List<Employees>> GetAllAsync();
        Task<Employees> GetByIdAsync(int Id);

        Task AddAsync(Employees employee);
        Task UpdateAsync(Employees employee);
        Task DeleteAsync(int Id);
        Task <List<EmployeeDepartmentDto>>GetEmployeeWithDepartment();
    }
}
