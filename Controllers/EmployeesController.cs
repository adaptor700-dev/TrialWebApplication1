using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrialWebApplication1.Data;
using TrialWebApplication1.Models;

[Route("staff")]
public class EmployeesController : Controller
{
    private readonly ApplicationDbContext _context;

    public EmployeesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Employees
    
    public async Task<IActionResult> IndexOld()
    {
        var employees = await _context.Employees.ToListAsync();
        return View(employees);
    }

    
    public async Task<IActionResult> IndexOld1(string searchTerm)
    {
        var employees = _context.Employees.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            employees = employees.Where(e =>
                e.Name.Contains(searchTerm) ||
                e.Department.Contains(searchTerm));
        }

        return View(await employees.ToListAsync());
    }

    [Route("details")]
    public async Task<IActionResult> Details(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
            return NotFound();

        return View(employee);
    }

    [HttpGet("/")]
    [HttpGet("list")]
    public async Task<IActionResult> Index(string searchTerm, int page = 1)

    {
        int pageSize = 2;

        var employees = _context.Employees.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            employees = employees.Where(e =>
                e.Name.Contains(searchTerm) ||
                e.Department.Contains(searchTerm));
        }

        var totalCount = await employees.CountAsync();

        var items = await employees
            .OrderBy(e => e.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        ViewBag.CurrentPage = page;

        return View(items);
    }


    // GET: /Employees/Create
    [HttpGet("create")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost("create")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Employee employee)
    {
        if (ModelState.IsValid)
        {
            bool emailExists = await _context.Employees
                .AnyAsync(e => e.Email == employee.Email);

            if (emailExists)
            {
                ModelState.AddModelError("Email", "This email is already registered.");
                return View(employee);
            }
            employee.CreatedOn = DateTime.Now;
            employee.IsDeleted = false;
            _context.Add(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(employee);
    }

    // GET: /Employees/Edit/5
    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Edit(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
            return NotFound();

        return View(employee);
    }

    [HttpPost("edit/{id}")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Employee employee)
    {
        if (id != employee.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            bool emailExists = await _context.Employees
                .AnyAsync(e => e.Email == employee.Email && e.Id != employee.Id);

            if (emailExists)
            {
                ModelState.AddModelError("Email", "This email is already registered.");
                return View(employee);
            }
            employee.UpdatedOn = DateTime.Now;
            _context.Update(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(employee);
    }


    // GET: /Employees/Delete/5
    [HttpGet("delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
            return NotFound();

        return View(employee);
    }

    // POST: /Employees/Delete/5
    [HttpPost("delete/{id}")]
    [ValidateAntiForgeryToken]
    //[HttpPost, ActionName("Delete")]    
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var employee = await _context.Employees.FindAsync(id);        

        employee.IsDeleted = true;
        employee.UpdatedOn = DateTime.Now;

        _context.Update(employee);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
