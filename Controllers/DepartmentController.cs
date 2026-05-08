using lab3.Data;
using lab3.DTOs;
using lab3.Models;
using lab3.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace lab3.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DepartmentController : ControllerBase
    {
        private readonly IGenericRepository<Department> _repo;
        private readonly AppDbContext _context;

        public DepartmentController(IGenericRepository<Department> repo, AppDbContext context)
        {
            _repo = repo;
            _context = context;
        }

        // GET /Department → returns all departments as DepartmentDTO
        [HttpGet]
        public IActionResult GetAll()
        {
            var departments = _context.Departments
                .Include(d => d.Students)
                .ToList();

            var result = departments.Select(d => new DepartmentDTO
            {
                DepartmentName = d.Name,
                EmployeeNames = string.IsNullOrWhiteSpace(d.Manager)
                    ? new List<string>()
                    : new List<string> { d.Manager },
                StudentsCount = d.Students.Count
            }).ToList();

            return Ok(result);
        }

        // GET /Department/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var department = _repo.GetByID(id);

            if (department == null)
                return NotFound($"Department with ID {id} not found.");

            return Ok(department);
        }

        // POST /Department
        [HttpPost]
        public IActionResult Create([FromBody] Department department)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _repo.Add(department);
            return CreatedAtAction(nameof(GetById), new { id = department.Id }, department);
        }

        // PUT /Department/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Department department)
        {
            if (id != department.Id)
                return BadRequest("ID in URL does not match ID in body.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = _repo.GetByID(id);
            if (existing == null)
                return NotFound($"Department with ID {id} not found.");

            _repo.Update(department);
            return NoContent();
        }

        // DELETE /Department/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var department = _repo.GetByID(id);

            if (department == null)
                return NotFound($"Department with ID {id} not found.");

            _repo.Remove(department);
            return NoContent();
        }
    }
}
