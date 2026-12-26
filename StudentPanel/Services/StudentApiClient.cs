using System.Net.Http.Json;
using StudentPanel.Models;

namespace StudentPanel.Services;

/// <summary>
/// Wdrożenie typed clienta - wszystkie żądania HTTP do API schowane w jednym miejscu.
/// Przy błędze HTTP rzuca <see cref="StudentApiException"/> z czytelnym komunikatem,
/// który komponenty pokują użytkownikowi przez komponent ApiError.
/// </summary>
public class StudentApiClient(HttpClient httpClient) : IStudentApiClient
{
    public async Task<IReadOnlyList<StudentDto>> GetStudentsAsync()
        => await GetFromJsonAsync<List<StudentDto>>("students");

    public Task<StudentDto> GetStudentAsync(int id)
        => GetFromJsonAsync<StudentDto>($"students/{id}");

    public Task<StudentDto> CreateStudentAsync(CreateStudentRequest request)
        => PostAsJsonAndReadAsync<StudentDto>("students", request);

    public async Task<IReadOnlyList<CourseDto>> GetCoursesAsync()
        => await GetFromJsonAsync<List<CourseDto>>("courses");

    public async Task<IReadOnlyList<StudentCourseDto>> GetStudentCoursesAsync(int studentId)
        => await GetFromJsonAsync<List<StudentCourseDto>>($"students/{studentId}/courses");

    public Task<StudentCourseDto> AssignCourseAsync(int studentId, AssignCourseRequest request)
        => PostAsJsonAndReadAsync<StudentCourseDto>($"students/{studentId}/courses", request);

    private async Task<T> GetFromJsonAsync<T>(string url)
    {
        using var response = await httpClient.GetAsync(url);
        await ThrowIfNotSuccessAsync(response);
        var result = await response.Content.ReadFromJsonAsync<T>();
        return result ?? throw new StudentApiException("API zwróciło pustą odpowiedź.");
    }

    private async Task<T> PostAsJsonAndReadAsync<T>(string url, object payload)
    {
        using var response = await httpClient.PostAsJsonAsync(url, payload);
        await ThrowIfNotSuccessAsync(response);
        var result = await response.Content.ReadFromJsonAsync<T>();
        return result ?? throw new StudentApiException("API zwróciło pustą odpowiedź.");
    }

    private static async Task ThrowIfNotSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        var body = await response.Content.ReadAsStringAsync();
        var reason = body.Length == 0 ? "brak szczegółów" : body[..Math.Min(body.Length, 300)];
        throw new StudentApiException(
            $"API zwróciło błąd {(int)response.StatusCode} ({response.StatusCode}): {reason}");
    }
}

/// <summary>Błąd komunikacji z API - komunikat można bezpiecznie pokazać użytkownikowi.</summary>
public class StudentApiException(string message) : Exception(message);
