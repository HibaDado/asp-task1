using System.ComponentModel.DataAnnotations;

namespace ManyToManyDemo.Models;

public class Student
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = "";

    public List<StudentCourse> StudentCourses { get; set; } = new();
}
