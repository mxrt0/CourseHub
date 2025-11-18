namespace CourseHub.Models;

public class Enrollment
{
    public string StudentId { get; set; }
    public ApplicationUser Student { get; set; }

    public int CourseId { get; set; }
    public Course Course { get; set; }

    public DateTime EnrolledOn { get; set; } = DateTime.UtcNow;
}
