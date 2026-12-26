# Panel studentów w Blazorze (ćwiczenia 12-13)

Mała aplikacja demonstracyjna: **REST API** (ASP.NET Core, dane w pamięci) + **aplikacja Blazor**
pobierająca dane przez `HttpClient` (typed client), z routingiem, formularzami z walidacją,
współdzielonym stanem, JS Interop, komponentami wielokrotnego użytku, layoutem i obsługą błędów.

```
cw12-13/
├── StudentPanelApi/   - proste REST API (dane w pamięci), port 5699
└── StudentPanel/      - aplikacja Blazor Web App, port 5799
```

## Jak uruchomić

Wymagania: .NET SDK 8.0 (projekty celują w `net8.0`; zbudowane też na SDK 10).

### 1. Uruchom API (w jednym terminalu)

```powershell
cd StudentPanelApi
dotnet run
# nasłuchuje: http://localhost:5699
```

### 2. Uruchom aplikację Blazor (w drugim terminalu)

```powershell
cd StudentPanel
dotnet run
# otwórz: http://localhost:5799
```

Adres API konfigurujesz w `StudentPanel/appsettings.json`:

```json
"StudentApi": { "BaseUrl": "http://localhost:5699" }
```

> **Uwaga weryfikacyjna:** aplikacja jest interaktywna (Blazor Server, SignalR) —
> pierwsze dane na stronach pobierają się i renderują po podłączeniu obwodu (po stronie JS).
> Sprawdzenie przez `Invoke-WebRequest` potwierdza tylko, że strony istnieją, zwracają 200
> i nie rzucają 500. Pełne zachowanie UI (tabela z danymi, formularze, licznik) zweryfikujesz
> w przeglądarce.

### Strony

| Trasa             | Opis                                                                 |
|-------------------|----------------------------------------------------------------------|
| `/`               | Strona główna (skrót do sekcji)                                      |
| `/students`       | Lista studentów z API (loading + błąd + tabela)                      |
| `/students/{id}`  | Szczegóły studenta, przypisane przedmioty, przypisanie przedmiotu    |
| `/students/create`| Formularz dodania studenta (walidacja Data Annotations)              |
| `/observed`       | Lista obserwowanych studentów                                        |
| `/{dowolna}`      | Strona 404 (nie pusty ekran)                                         |

## Który wariant Blazora i dlaczego

Wybrany wariant: **Blazor Web App z interaktywnością Server**, ustawiony na **pełną
interaktywność całej aplikacji** (w SDK 10 szablonu to opcja `-int Server -ai`,
odpowiednik dawnego `-interactivity Full`; w SDK 8: `dotnet new blazor -int Server -interactivity Full`).

Dlaczego Full, a nie Per-Circuit:

1. **Licznik obserwowanych w layoutcie musi być reaktywny na każdej stronie.**
   W trybie Per-Circuit layout (`MainLayout`) pozostaje statycznie renderowany,
   gdy tylko pojedyncze strony są interaktywne — komponent licznika
   (`ObservedCount`) nie mógłby wtedy subskrybować zdarzeń serwisu i
   wywoływać `StateHasChanged`.
2. W tej małej aplikacji nie potrzebujemy zalet SSR/statycznego renderowania
   (SEO, szybkość pierwszego bajta), więc najprościej mieć całe drzewo
   interaktywne: routing, formularze, zdarzenia i współdzielony stan
   działają wszędzie bez doczepiania `@rendermode` do każdego komponentu.
3. Model obwodów (circuit) i zakresów DI pozostaje ten sam: każde połączenie
   użytkownika = osobny obwód Blazor Server = osobny zakres Scoped.
4. **Wyłączony prerendering** (`Components/App.razor`:
   `new InteractiveServerRenderMode(prerender: false)` na `Routes` i `HeadOutlet`).
   W .NET 8 podczas pre-renderowania komponenty są instancjonowane bez DI
   (statyczny render nie udostępnia kontenera), a nasze komponenty (layout,
   strony, `ObservedCount`) mają konstruktory z serwisami. Dzięki `prerender: false`
   treść strony renderuje wyłącznie obwód Blazor Server (po podłączeniu JS),
   gdzie DI działa normalnie. W .NET 9+ ten problem nie występuje.

## Gdzie co (mapa mechanizmów z wykładu)

### Typed client (komunikacja z API)

- `StudentPanel/Services/IStudentApiClient.cs` — interfejs.
- `StudentPanel/Services/StudentApiClient.cs` — wdrożienie na `HttpClient`
  (`GetFromJsonAsync`, `PostAsJsonAsync`, tłumaczenie błędów HTTP na
  `StudentApiException` z czytelnym komunikatem).
- Rejestracja: `Program.cs` → `AddHttpClient<IStudentApiClient, StudentApiClient>`
  z `BaseAddress` z konfiguracji. **Żaden komponent nie tworzy `new HttpClient`.**
- Dane studentów/przedmiotów płyną wyłącznie przez HTTP — nie ma "krótkiej drogi"
  przez zwykły serwis (StateContainer trzyma tylko identyfikatory obserwowanych).

### Cykl życia komponentów

- **`OnInitializedAsync`** — dane potrzebne raz przy starcie komponentu:
  - `Students.razor` — pobranie listy studentów,
  - `StudentDetails.razor` — pobranie listy przedmiotów (do formularza przypisania),
  - `ObservedStudents.razor` — pobranie listy + subskrypcja zmian stanu.
- **`OnParametersSetAsync`** — dane zależne od parametru trasy:
  - `StudentDetails.razor` (`[Parameter] int Id`) — pobiera studenta i jego
    przypisania; ponawiane przy każdej zmianie `Id` (np. nawigacja
    `/students/1` → `/students/2`).
- **`OnAfterRenderAsync(firstRender)`** — kod zależny od DOM:
  - `CreateStudent.razor` — po pierwszym odrysowaniu ustawia fokus na polu
    "Numer indeksu" przez JS Interop (`focusElement`). `firstRender == true`
    tylko po pierwszym renderze, więc nie robimy tego przy każdej zmianie stanu.

### Formularz EditForm + walidacja Data Annotations

- `CreateStudent.razor` — `EditForm` z `Model=`, `DataAnnotationsValidator`,
  `InputText`/`InputNumber`, `ValidationMessage` przy każdym polu i
  `ValidationSummary`; `OnValidSubmit` (wywoływane tylko po validnym modelu)
  → `IStudentApiClient.CreateStudentAsync` → `NavigationManager.NavigateTo("/students/{nowyId}")`.
- Reguły: `IndexNumber`/`FirstName`/`LastName` — `[Required]`;
  `Email` — `[Required]` + `[EmailAddress]`; `Semester` — `[Range(1,8)]`.
- `StudentDetails.razor` — drugi `EditForm` (przypisanie przedmiotu) z
  `InputSelect`; model `CourseAssignFormModel` ma `[Required]` + `[Range(1, ...)]`
  na `int? CourseId` — pusty wybór (null) i "0" są odrzucane, więc wybierz
  istniejący przedmiot z listy pobranej z API.

### StateContainer (współdzielony stan)

- `StudentPanel/Services/ObservedStudentsService.cs` — `HashSet<int>`
  obserwowanych studentów, metody `Follow`/`Unfollow`, licznik `Count`
  i zdarzenie `Changed`.
- Rejestracja: `Program.cs` → **`AddScoped`** (NIE Singleton — patrz pytania).
- Zmiana stanu z dowolnej strony (przycisk "Obserwuj") → zdarzenie `Changed` →
  - `Layout/ObservedCount.razor` (licznik w layoutcie) wywołuje `StateHasChanged`,
  - `ObservedStudents.razor` odświeża filtrowaną listę (subskrypcja + `Dispose`).

### JS Interop

- `wwwroot/js/app.js` — zwykły skrypt (NIE moduł ES, więc nie ma
  `IAsyncDisposable` do zwalniania — nie trzymamy żadnej referencji do modułu).
- Przykład 1 (sensowny, bo schowek potrafi tylko przeglądarka):
  `StudentDetails.razor` → przycisk "Kopiuj e-mail" →
  `IJSRuntime.InvokeAsync<string>("copyToClipboard", email)`.
- Przykład 2 (kod zależny od DOM): `CreateStudent.razor` → `OnAfterRenderAsync`
  → `InvokeVoidAsync("focusElement", "#indexNumberInput")`.
- W aplikacji nie używamy JS do rzeczy, które Blazor robi sam (renderowanie,
  nawigacja, stan) — interop tylko w punktach, gdzie trzeba wyjść poza .NET.

### Komponenty wielokrotnego użytku

- `Shared/DataTable.razor` — tabela szablonowana: `@typeparam TItem`,
  `Items`, `Header` (`RenderFragment`) i `Cell` (**`RenderFragment<TItem>`**).
  Użyty w **trzech** miejscach: `Students.razor`, `ObservedStudents.razor`,
  `StudentDetails.razor` (tabela przypisań).
- `Shared/LoadingPanel.razor` — wspólny spinner (3 strony).
- `Shared/ApiError.razor` — wspólny komunikat błędu API (+ opcjonalny retry).
- `Layout/MainLayout.razor` + `Layout/NavMenu.razor` — layout z menu (`NavLink`).

### ErrorBoundary

- `StudentDetails.razor` — cały panel szczegółów jest zawinięty w `<ErrorBoundary>`
  z szablonem `<ErrorContent>`. Awaria fragmentu (wyjątek w renderze/danych)
  pokazuje czytelny komunikat i przycisk "Spróbuj ponownie" zamiast zabicia
  całego obwodu. W .NET 8 `ErrorBoundary` nie ma publicznej metody `Restart()`,
  więc przycisk warunkowo odmontowuje cały `<ErrorBoundary>` (razem z jego
  stanem błędu) i po chwili montuje świeżą instancję — panel startuje od zera.
- ErrorBoundary **nie zastępuje** obsługi błędów biznesowych — błędy HTTP
  (API niedostępne, 404, 409, 400) łapiemy w `try/catch` i pokazujemy
  przez `ApiError`; boundary łapie tylko niespodziewane błędy renderowania.

## Pytania do README

**1. Czym różni się `OnInitializedAsync` od `OnParametersSetAsync`?**
`OnInitializedAsync` wywoływa się raz, po utworzeniu komponentu i przed
pierwszym odrysowaniem — dobre na dane niezależne od trasy (np. lista
przedmiotów). `OnParametersSetAsync` wywoływa się przy **każdej** zmianie
parametrów (start i nawigacja między stronami o innym `id`) — dobre na dane
zależne od parametrów trasy (np. szczegóły studenta dla `/students/{id}`),
bo dzięki temu przy nawigacji `/students/1` → `/students/2` komponent
pobierze nowe dane.

**2. Dlaczego kod zależny od DOM uruchamiamy w `OnAfterRenderAsync`?**
Podczas renderowania Blazor buduje drzewo komponentów i zapisuje zmiany
do bufora (RenderTree) — elementy HTML **jeszcze nie istnieją** w dokumencie.
Dopiero po odrysowaniu DOM jest dostępny, więc `document.querySelector`,
`focus()`, biblioteki DOM czy moduły JS można wołać dopiero w
`OnAfterRenderAsync`. Parametr `firstRender` pozwala wykonać coś tylko raz
(po pierwszym renderze), np. autofocus pola.

**3. Dlaczego w Blazor Server trzeba uważać ze stanem jako Singleton?**
Singleton jest jedną instancją na **cały proces** — współdzieloną między
wszystkimi obwodami (użytkownikami). Stan użytkownika (np. obserwowani
studenci) "przecieka" między użytkownikami: licznik w layoutcie pokazywałby
sumę obserwów wszystkich osób, a kliknięcie jednego użytkownika zmieniało
stan innych. Dodatkowo współdzielony stan wymaga własnej synchronizacji
wątków. `Scoped` daje osobną instancję na obwód (połączenie) — dokładnie
właściwą granicę życia dla stanu sesji użytkownika.

**4. Co daje typed client w porównaniu z `HttpClient` bezpośrednio w komponentach?**
Typed client (`AddHttpClient<IStudentApiClient, StudentApiClient>`) centralizuje
wszystkie żądania: nazwy endpointów, deserializację DTO i obsługę błędów HTTP
mieszkają w jednym miejscu. Komponenty wołają czytelne metody
(`GetStudentsAsync`, `AssignCourseAsync`) zamiast składać URL-e i parsować
JSON; łatwiej testować (mockujemy interfejs), łatwiej zmieniać API (jedno
miejsce) i unikamy rozproszonych, ręcznie tworzonych `HttpClient`.

**5. Czym różni się `NavLink` od zwykłego `<a>`?**
`NavLink` to komponent routingu Blazora: nawiguje **bez przeładowania strony**
(zarządzanie przez `NavigationManager`/router), a ponadto sam podświetla
aktywny element (dodaje klasę `active`, gdy `href` odpowiada bieżącej trasie,
z opcją `NavLinkMatch.All` dla dopasowania całej ścieżki). Zwykły `<a>`
przeładowuje stronę i nie zna nic o routingu.

**6. Do czego służy `RenderFragment<T>`?**
To delegate (szablon) renderujący fragment UI **dla podanego elementu typu T**
(`Action<T, RenderTreeBuilder>`). Pozwala komponentowi ogólnemu (np. `DataTable`)
nie wiedzieć, co renderuje — rodzic podaje szablon wiersza
(`<Cell Context="student">...</Cell>`), a komponent wywołuje go dla każdego
elementu kolekcji. Dzięki temu jeden komponent tabeli obsługuje różne dane
(studenci, przypisania) bez parametryzacji kolumn.

**7. Kiedy JS Interop ma sens, a kiedy lepiej zostać przy Blazorze?**
Ma sens, gdy potrzebujemy **zdolności przeglądarki niedostępnej z .NET**:
schowek, `localStorage`, API kamer, wydajne animacje, biblioteki JS,
bezpośredni dostęp do DOM. Nie ma sensu do rzeczy, które Blazor robi sam
(renderowanie, reaktywny stan, nawigacja, zdarzenia kliknięć) — wtedy tylko
dodaje asynchroniczności, koszt marquee i utrudnia testy. Reguła: najpierw
sprawdź, czy komponent .NET wystarczy.

**8. Jaki problem rozwiązuje `ErrorBoundary` i czego nie zastępuje?**
Złapuje **niespodziewane** wyjątki z renderowania potomnego fragmentu
i pokazuje zastępczy UI (`ErrorContent`) zamiast zrzutu całego obwodu/aplikacji
— reszta strony (menu, licznik) nadal działa, a user może spróbować ponownie.
Nie zastępuje obsługi błędów biznesowych: błędy, których się spodziewamy
(brak internetu, 404/409 z API, błędy walidacji), powinny być łapane
normalnie (`try/catch`, walidacja formularzy) i pokazywane przez
`ApiError`/komunikaty — boundary to bezpiecznik na ostatnią chwilę, nie strategia.

## Co zweryfikować ręcznie w przeglądarce

HTTP potwierdza tylko istnienie stron (200); interakcje wymagają przeglądarki:

1. `http://localhost:5799/students` — tabela z 4 studentami (3 z seed + dodany testowo),
   przyciski "Obserwuj"; licznik w pasku u góry rośnie po kliknięciu.
2. Klik imienia → `/students/{id}` — szczegóły, e-mail z przyciskiem "Kopiuj"
   (sprawdź schowek), lista przypisań, formularz przypisania przedmiotu
   (walidacja: pusty wybór = błąd; przypisanie → pozycja w tabeli;
   duplikat → czytelny błąd 409 z API).
3. `/students/create` — autofocus na "Numer indeksu"; pusty formularz =
   komunikaty walidacji pod polami + podsumowanie; poprawny formularz →
   przekierowanie na `/students/{nowyId}`.
4. `/observed` — tylko obserwowani; "Przestań obserwować" usuwa z listy
   i zmniejsza licznik w layoutcie; nawigacja między stronami zachowuje stan.
5. Losowa trasa (np. `/xyz`) → strona 404, nie pusty ekran.
6. Zatrzymaj API (`Ctrl+C` w terminalu API) i odśwież `/students` →
   czytelny komunikat "Błąd API: ..." + przycisk "Spróbuj ponownie".
