using StudentPanelApi.Data;
using StudentPanelApi.Models;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// GET /api/students - lista studentów
app.MapGet("/api/students", () => AppData.Students.ToList());

// GET /api/students/{id} - szczegóły studenta (404, gdy nie istnieje)
app.MapGet("/api/students/{id:int}", (int id) =>
{
    var student = AppData.Students.FirstOrDefault(s => s.Id == id);
    return student is null ? Results.NotFound() : Results.Ok(student);
});

// POST /api/students - dodanie studenta (201 + nowa lokalizacja)
app.MapPost("/api/students", (CreateStudentRequest request) =>
{
    var student = new StudentDto
    {
        Id = AppData.NextStudentId++,
        IndexNumber = request.IndexNumber,
        FirstName = request.FirstName,
        LastName = request.LastName,
        Email = request.Email,
        Semester = request.Semester
    };
    AppData.Students.Add(student);
    return Results.Created($"/api/students/{student.Id}", student);
});

// GET /api/courses - lista przedmiotów
app.MapGet("/api/courses", () => AppData.Courses.ToList());

// GET /api/students/{id}/courses - przedmioty przypisane studentowi
app.MapGet("/api/students/{id:int}/courses", (int id) =>
{
    if (AppData.Students.FirstOrDefault(s => s.Id == id) is null)
        return Results.NotFound();
    return Results.Ok(AppData.Assignments.Where(a => a.StudentId == id).ToList());
});

// POST /api/students/{id}/courses - przypisanie przedmiotu studentowi
app.MapPost("/api/students/{id:int}/courses", (int id, AssignCourseRequest request) =>
{
    if (AppData.Students.FirstOrDefault(s => s.Id == id) is null)
        return Results.NotFound();
    if (AppData.Courses.FirstOrDefault(c => c.Id == request.CourseId) is null)
        return Results.BadRequest(new { error = "Podany przedmiot nie istnieje." });
    if (AppData.Assignments.Any(a => a.StudentId == id && a.CourseId == request.CourseId))
        return Results.Conflict(new { error = "Ten przedmiot jest już przypisany do studenta." });

    var assignment = new StudentCourseDto
    {
        StudentId = id,
        CourseId = request.CourseId,
        AssignedAt = DateTime.Now
    };
    AppData.Assignments.Add(assignment);
    return Results.Created($"/api/students/{id}/courses", assignment);
});

app.Run();
