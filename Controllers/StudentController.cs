using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ManyToManyDemo.Data;
using ManyToManyDemo.Models;

namespace ManyToManyDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public StudentsController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> CreateStudent(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return BadRequest("Student name is required");

        var student = new Student { Name = name };
        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        return Created("", student);
    }

    [HttpGet]
    public async Task<IActionResult> GetStudents()
    {
        var students = await _db.Students
            .Include(s => s.StudentCourses)
            .ThenInclude(sc => sc.Course)
            .Select(s => new
            {
                s.Id,
                s.Name,
                Courses = s.StudentCourses.Select(sc => sc.Course.Title)
            })
            .ToListAsync();

        return Ok(students);
    }
}
