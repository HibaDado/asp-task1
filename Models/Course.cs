using System.ComponentModel.DataAnnotations;

namespace ManyToManyDemo.Models;

public class Course
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Title { get; set; } = "";

    public List<StudentCourse> StudentCourses { get; set; } = new();
}
