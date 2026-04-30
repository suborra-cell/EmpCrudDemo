// Controllers/EmployeesController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class EmployeesController : ControllerBase
	{
		private readonly AppDbContext _context;

		public EmployeesController(AppDbContext context)
		{
			_context = context;
		}

		// ✅ GET ALL
		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var employees = await _context.Employees.ToListAsync();
			return Ok(employees);
		}

		// ✅ GET BY ID
		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(int id)
		{
			var emp = await _context.Employees.FindAsync(id);

			if (emp == null)
				return NotFound($"Employee with ID {id} not found");

			return Ok(emp);
		}

		// ✅ CREATE
		[HttpPost]
		public async Task<IActionResult> Create(Employee emp)
		{
			_context.Employees.Add(emp);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetById), new { id = emp.Id }, emp);
		}

		// ✅ UPDATE
		[HttpPut("{id}")]
		public async Task<IActionResult> Update(int id, Employee emp)
		{
			if (id != emp.Id)
				return BadRequest("ID mismatch");

			var existing = await _context.Employees.FindAsync(id);
			if (existing == null)
				return NotFound();

			existing.Name = emp.Name;
			existing.Role = emp.Role;
			existing.Salary = emp.Salary;

			await _context.SaveChangesAsync();

			return Ok(existing);
		}

		// ✅ DELETE
		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			var emp = await _context.Employees.FindAsync(id);

			if (emp == null)
				return NotFound();

			_context.Employees.Remove(emp);
			await _context.SaveChangesAsync();

			return Ok($"Employee {id} deleted");
		}
	}
}