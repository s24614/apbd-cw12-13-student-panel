namespace StudentPanelApi.Models;

/// <summary>Żądanie dodania nowego studenta (POST /api/students).</summary>
public class CreateStudentRequest
{
    public string IndexNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Semester { get; set; }
}

/// <summary>Żądanie przypisania przedmiotu studentowi (POST /api/students/{id}/courses).</summary>
public class AssignCourseRequest
{
    public int CourseId { get; set; }
}
