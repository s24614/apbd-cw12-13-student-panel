using System.ComponentModel.DataAnnotations;

namespace StudentPanel.Models;

/// <summary>
/// Model formularza "Dodaj studenta" z walidacją Data Annotations
/// (używany przez EditForm na stronie /students/create).
/// </summary>
public class StudentFormModel
{
    [Required(ErrorMessage = "Numer indeksu jest wymagany.")]
    public string? IndexNumber { get; set; }

    [Required(ErrorMessage = "Imię jest wymagane.")]
    public string? FirstName { get; set; }

    [Required(ErrorMessage = "Nazwisko jest wymagane.")]
    public string? LastName { get; set; }

    [Required(ErrorMessage = "Adres e-mail jest wymagany.")]
    [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail.")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Semestr jest wymagany.")]
    [Range(1, 8, ErrorMessage = "Semestr musi być liczbą od 1 do 8.")]
    public int? Semester { get; set; }
}

/// <summary>
/// Model formularza przypisania przedmiotu (strona szczegółów studenta).
/// CourseId = null oznacza "nic nie wybrano" - blokuje go atrybut [Required];
/// [Range(1, ...)] gwarantuje, że wybrano istniejący przedmiot (wszystkie
/// opcje w select mają identyfikatory >= 1).
/// </summary>
public class CourseAssignFormModel
{
    [Required(ErrorMessage = "Wybierz istniejący przedmiot z listy.")]
    [Range(1, int.MaxValue, ErrorMessage = "Wybierz istniejący przedmiot z listy.")]
    public int? CourseId { get; set; }
}
