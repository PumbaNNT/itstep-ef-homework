// NP http: клієнт для Star Wars API (https://swapi.py4e.com/documentation)
// Користувач обирає ресурс: People, Films, Starships, Vehicles, Species, Planets.
// Списки посторінкові (поле "next"), тому показуємо сторінками по 10 записів.
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

using var http = new HttpClient { BaseAddress = new Uri("https://swapi.py4e.com/api/"), Timeout = TimeSpan.FromSeconds(30) };

var resources = new (string Title, string Path, Func<JsonElement, string> Format)[]
{
    ("People", "people/", e => $"{S(e, "name"),-25} зріст: {S(e, "height"),-5} вага: {S(e, "mass"),-6} народж.: {S(e, "birth_year"),-8} стать: {S(e, "gender")}"),
    ("Films", "films/", e => $"Епізод {S(e, "episode_id")}: {S(e, "title"),-25} режисер: {S(e, "director"),-17} дата: {S(e, "release_date")}"),
    ("Starships", "starships/", e => $"{S(e, "name"),-30} модель: {S(e, "model"),-35} клас: {S(e, "starship_class")}"),
    ("Vehicles", "vehicles/", e => $"{S(e, "name"),-28} модель: {S(e, "model"),-30} клас: {S(e, "vehicle_class")}"),
    ("Species", "species/", e => $"{S(e, "name"),-16} класифікація: {S(e, "classification"),-12} мова: {S(e, "language")}"),
    ("Planets", "planets/", e => $"{S(e, "name"),-16} клімат: {S(e, "climate"),-22} населення: {S(e, "population")}")
};

while (true)
{
    Console.WriteLine("\n===== Star Wars API =====");
    for (int i = 0; i < resources.Length; i++) Console.WriteLine($"{i + 1}. {resources[i].Title}");
    Console.WriteLine("7. Пошук за назвою");
    Console.WriteLine("0. Вихід");
    Console.Write("Ваш вибір: ");
    string? choice = Console.ReadLine()?.Trim();

    if (choice is null or "0") return;
    if (choice == "7")
    {
        await SearchAsync();
        continue;
    }
    if (int.TryParse(choice, out int index) && index >= 1 && index <= resources.Length)
    {
        var r = resources[index - 1];
        await ShowListAsync(r.Title, r.Path, r.Format);
    }
}

async Task ShowListAsync(string title, string url, Func<JsonElement, string> format)
{
    string? next = url;
    int page = 1;
    while (next != null)
    {
        Page? data;
        try
        {
            data = await http.GetFromJsonAsync<Page>(next);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            Console.WriteLine($"Помилка запиту: {ex.Message}");
            return;
        }
        if (data == null) return;

        Console.WriteLine($"\n--- {title}: сторінка {page} (усього записів: {data.Count}) ---");
        foreach (var item in data.Results) Console.WriteLine(format(item));

        next = data.Next;
        if (next == null) break;
        Console.Write("\nEnter — наступна сторінка, q — до меню: ");
        if ((Console.ReadLine() ?? "q").Trim().Equals("q", StringComparison.OrdinalIgnoreCase)) break;
        page++;
    }
}

async Task SearchAsync()
{
    Console.Write("Ресурс (1-6): ");
    if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > resources.Length) return;
    Console.Write("Що шукати: ");
    string query = Console.ReadLine()?.Trim() ?? "";
    var r = resources[index - 1];
    await ShowListAsync($"{r.Title} — пошук \"{query}\"", $"{r.Path}?search={Uri.EscapeDataString(query)}", r.Format);
}

static string S(JsonElement e, string property) =>
    e.TryGetProperty(property, out var value) ? value.ToString() : "—";

record Page(
    [property: JsonPropertyName("count")] int Count,
    [property: JsonPropertyName("next")] string? Next,
    [property: JsonPropertyName("results")] List<JsonElement> Results);
