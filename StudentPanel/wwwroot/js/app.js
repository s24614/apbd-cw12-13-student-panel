// Proste funkcje JS Interop (zwykły skrypt, NIE moduł ES -
// dlatego nie trzeba zwalniać żadnych referencji IAsyncDisposable).
// Wywoływane z Blazora przez IJSRuntime (zob. StudentDetails.razor i CreateStudent.razor).

// Kopiuje tekst do schowka i zwraca krótki komunikat (ok / błąd).
window.copyToClipboard = async function (text) {
    try {
        await navigator.clipboard.writeText(text);
        return "Skopiowano do schowka.";
    } catch (err) {
        return "Nie udało się skopiować do schowka: " + err.message;
    }
};

// Ustawia fokus na elemencie DOM (selector CSS) - użyte po pierwszym
// wyrenderowaniu formularza, żeby użytkownik od razu mógł pisać.
window.focusElement = function (selector) {
    const element = document.querySelector(selector);
    if (element) {
        element.focus();
    }
};
