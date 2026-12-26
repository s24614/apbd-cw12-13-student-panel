namespace StudentPanel.Services;

/// <summary>
/// StateContainer: współdzielony stan "obserwowanych studentów".
///
/// Zarejestrowany jako Scoped (zob. Program.cs). W Blazor Server każdy obwód
/// (circuit) - czyli każde połączenie użytkownika z serwerem - dostaje
/// WŁASNĄ instancję, więc stan jednego użytkownika nie "przecieka" do drugiego.
/// Rejestracja jako Singleton dałaby jedną instancję na cały serwer - licznik
/// obserwowanych byłby wspólny dla wszystkich użytkowników, a do tego
/// współdzielony stan wymagałby własnej synchronizacji wątków.
///
/// Zmiany stanu sygnalizuje zdarzeniem <see cref="Changed"/> - komponenty
/// (np. licznik w layoutcie) subskrybują je i wywołują StateHasChanged.
/// </summary>
public class ObservedStudentsService
{
    private readonly HashSet<int> _observedIds = new();

    /// <summary>Wyzwalane po każdej zmianie stanu (Follow/Unfollow).</summary>
    public event Action? Changed;

    /// <summary>Liczba obserwowanych studentów (widoczna w layoutcie).</summary>
    public int Count => _observedIds.Count;

    public bool IsObserved(int studentId) => _observedIds.Contains(studentId);

    /// <summary>Oznacz studenta jako obserwowanego.</summary>
    public void Follow(int studentId)
    {
        if (_observedIds.Add(studentId))
            Changed?.Invoke();
    }

    /// <summary>Zdjąć studenta z obserwowanych.</summary>
    public void Unfollow(int studentId)
    {
        if (_observedIds.Remove(studentId))
            Changed?.Invoke();
    }
}
