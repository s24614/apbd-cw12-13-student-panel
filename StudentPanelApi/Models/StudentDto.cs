namespace StudentPanelApi.Models;

/// <summary>Dane studenta zwracane przez API.</summary>
public class StudentDto
{
    public int Id { get; set; }
    public string IndexNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Semester { get; set; }
}
