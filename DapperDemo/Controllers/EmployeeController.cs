using DapperDemo.Models;
using DapperDemo.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DapperDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController: ControllerBase
    {
        private readonly IEmployeeRepositories _repository;

        public EmployeeController(IEmployeeRepositories repository)
        {
            _repository = repository;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _repository.GetAllAsync();
            return Ok(employees);

        }
        [HttpGet("with-department")]
        public async Task<IActionResult> GetAllemployandDepartment()
        {
            var employees = await _repository.GetEmployeeWithDepartment();
            return Ok(employees);

        }
        [HttpGet("Id")]
        public async Task<IActionResult> GetById(int Id)
        {
            var user = await  _repository.GetByIdAsync(Id);
            return Ok(user);

        }
        [HttpPost]
        public async Task<ActionResult> AddAsync(Employees employee)
        {
            await _repository.AddAsync(employee);
            return CreatedAtAction("GetById", new { Id = employee.EmployeeId }, employee);
        }
        [HttpPut("{Id}")]
        public async Task<ActionResult> Update(int Id, Employees employee)
        {
            var existing = await _repository.GetByIdAsync(Id);
            if (existing == null)
            {
                return NotFound("User not found");
            }
            employee.EmployeeId = Id;

            await _repository.UpdateAsync(employee);
            return NoContent();

            
        }
        [HttpDelete("{Id}")]
        public async Task<ActionResult> Delete(int Id, Employees employee)
        {
            var existing = await _repository.GetByIdAsync(Id);
            if (existing == null)
            {
                return NotFound("User not found");
            }
            //employee.EmployeeId = Id;

            await _repository.DeleteAsync(Id);
            return NoContent();


        }
    }
}
