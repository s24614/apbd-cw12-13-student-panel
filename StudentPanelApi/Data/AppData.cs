using StudentPanelApi.Models;

namespace StudentPanelApi.Data;

/// <summary>
/// Prosty magazyn danych w pamięci (state jest tracony po zatrzymaniu procesu API).
/// Wystarczający dla ćwiczenia - pełna lista danych startowych poniżej.
/// </summary>
public static class AppData
{
    public static List<StudentDto> Students { get; } = new()
    {
        new() { Id = 1, IndexNumber = "100001", FirstName = "Anna", LastName = "Kowalska", Email = "anna.kowalska@st.example.com", Semester = 3 },
        new() { Id = 2, IndexNumber = "100002", FirstName = "Piotr", LastName = "Nowak", Email = "piotr.nowak@st.example.com", Semester = 1 },
        new() { Id = 3, IndexNumber = "100003", FirstName = "Magdalena", LastName = "Wisniewska", Email = "magda.wisniewska@st.example.com", Semester = 5 }
    };

    public static List<CourseDto> Courses { get; } = new()
    {
        new() { Id = 1, Name = "Architektura oprogramowania", Ects = 6 },
        new() { Id = 2, Name = "Bazy danych", Ects = 5 },
        new() { Id = 3, Name = "Sieci komputerowe", Ects = 4 },
        new() { Id = 4, Name = "Algorytmy i struktury danych", Ects = 7 }
    };

    public static List<StudentCourseDto> Assignments { get; } = new()
    {
        new() { StudentId = 1, CourseId = 1, AssignedAt = new DateTime(2026, 2, 10) },
        new() { StudentId = 1, CourseId = 2, AssignedAt = new DateTime(2026, 2, 11) },
        new() { StudentId = 2, CourseId = 4, AssignedAt = new DateTime(2026, 1, 15) }
    };

    /// <summary>Następny wolny identyfikator studenta.</summary>
    public static int NextStudentId { get; set; } = 4;
}
