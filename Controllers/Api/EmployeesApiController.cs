using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrialWebApplication1.Data;
using TrialWebApplication1.Models;

namespace TrialWebApplication1.Controllers.Api
{
    [Route("api/employees")]
    [ApiController]
    public class EmployeesApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EmployeesApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/employees
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _context.Employees
                .Where(e => !e.IsDeleted)
                .ToListAsync();

            return Ok(employees);
        }

        // GET: api/employees/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        // POST: api/employees
        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            bool emailExists = await _context.Employees
                .AnyAsync(e => e.Email == employee.Email && !e.IsDeleted);

            if (emailExists)
                return BadRequest("Email already exists");

            employee.CreatedOn = DateTime.Now;
            employee.IsDeleted = false;

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = employee.Id }, employee);
        }

        // PUT: api/employees/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Employee employee)
        {
            if (id != employee.Id)
                return BadRequest();

            bool emailExists = await _context.Employees
                .AnyAsync(e => e.Email == employee.Email && e.Id != id && !e.IsDeleted);

            if (emailExists)
                return BadRequest("Email already exists");

            var dbEmployee = await _context.Employees.FindAsync(id);
            if (dbEmployee == null || dbEmployee.IsDeleted)
                return NotFound();

            dbEmployee.Name = employee.Name;
            dbEmployee.Email = employee.Email;
            dbEmployee.Department = employee.Department;
            dbEmployee.Salary = employee.Salary;
            dbEmployee.DateOfJoining = employee.DateOfJoining;
            dbEmployee.UpdatedOn = DateTime.Now;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/employees/5 (Soft delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null || employee.IsDeleted)
                return NotFound();

            employee.IsDeleted = true;
            employee.UpdatedOn = DateTime.Now;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
