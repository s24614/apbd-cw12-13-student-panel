using StudentPanel.Models;

namespace StudentPanel.Services;

/// <summary>
/// Typed client do REST API panelu studentów.
/// Rejestrowany przez AddHttpClient&lt;IStudentApiClient, StudentApiClient&gt; -
/// dzięki temu żaden komponent nie tworzy HttpClient przez "new".
/// </summary>
public interface IStudentApiClient
{
    Task<IReadOnlyList<StudentDto>> GetStudentsAsync();
    Task<StudentDto> GetStudentAsync(int id);
    Task<StudentDto> CreateStudentAsync(CreateStudentRequest request);
    Task<IReadOnlyList<CourseDto>> GetCoursesAsync();
    Task<IReadOnlyList<StudentCourseDto>> GetStudentCoursesAsync(int studentId);
    Task<StudentCourseDto> AssignCourseAsync(int studentId, AssignCourseRequest request);
}
