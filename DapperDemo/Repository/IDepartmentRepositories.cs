using DapperDemo.Models;

namespace DapperDemo.Repository
{
    public interface IDepartmentRepositories
    {
        public Task<List<Departments>> GetAllDepartment();
        public Task<Departments> GetById(int Id);

        public Task Add();
        public Task Update();
        public Task Delete();


    }
}
