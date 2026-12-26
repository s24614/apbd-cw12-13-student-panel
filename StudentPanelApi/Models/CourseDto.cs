namespace StudentPanelApi.Models;

/// <summary>Dane przedmiotu zwracane przez API.</summary>
public class CourseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Ects { get; set; }
}
