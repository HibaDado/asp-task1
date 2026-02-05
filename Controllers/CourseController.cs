using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ManyToManyDemo.Data;
using ManyToManyDemo.Models;

namespace ManyToManyDemo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public CoursesController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> CreateCourse(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return BadRequest("Course title is required");

        var course = new Course { Title = title };
        _db.Courses.Add(course);
        await _db.SaveChangesAsync();

        return Created("", course);
    }

    [HttpGet]
    public async Task<IActionResult> GetCourses()
    {
        var courses = await _db.Courses
            .Include(c => c.StudentCourses)
            .ThenInclude(sc => sc.Student)
            .Select(c => new
            {
                c.Id,
                c.Title,
                Students = c.StudentCourses.Select(sc => sc.Student.Name)
            })
            .ToListAsync();

        return Ok(courses);
    }
}
