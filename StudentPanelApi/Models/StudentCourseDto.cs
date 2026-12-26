namespace StudentPanelApi.Models;

/// <summary>Przypisanie przedmiotu do studenta.</summary>
public class StudentCourseDto
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime AssignedAt { get; set; }
}
