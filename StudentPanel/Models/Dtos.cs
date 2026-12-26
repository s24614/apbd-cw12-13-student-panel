// Kopie typów DTO po stronie klienta (odzwierciedlają modele API).
// Przy większym systemie można wyodrębnić wspólną bibliotekę projektów.

namespace StudentPanel.Models;

/// <summary>Student - odpowiada StudentDto z API.</summary>
public class StudentDto
{
    public int Id { get; set; }
    public string IndexNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Semester { get; set; }
}

/// <summary>Przedmiot - odpowiada CourseDto z API.</summary>
public class CourseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Ects { get; set; }
}

/// <summary>Przypisanie przedmiotu studentowi - odpowiada StudentCourseDto z API.</summary>
public class StudentCourseDto
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime AssignedAt { get; set; }
}

/// <summary>Żądanie POST /api/students.</summary>
public class CreateStudentRequest
{
    public string IndexNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Semester { get; set; }
}

/// <summary>Żądanie POST /api/students/{id}/courses.</summary>
public class AssignCourseRequest
{
    public int CourseId { get; set; }
}
