using System.ComponentModel.DataAnnotations;

namespace CourseHub.ViewModels;

public class CreateCourseViewModel
{
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = null!;

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = null!;
}
