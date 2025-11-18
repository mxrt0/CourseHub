using System.ComponentModel.DataAnnotations;

namespace CourseHub.Models;

public class Course
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; }

    public string Description { get; set; }
    public string InstructorId { get; set; }
    public ApplicationUser Instructor { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; }
}
