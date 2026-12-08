// C# collections: generics, ітератори, Dictionary
using System.Text;
using Generics;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// ===== Завдання 1. Generic-метод Swap =====
Console.WriteLine("===== Завдання 1. Swap<T> =====");
int a = 5, b = 10;
Utils.Swap(ref a, ref b);
Console.WriteLine($"int: a = {a}, b = {b}");
string s1 = "перший", s2 = "другий";
Utils.Swap(ref s1, ref s2);
Console.WriteLine($"string: s1 = {s1}, s2 = {s2}");

// ===== Завдання 2. Generic-стек =====
Console.WriteLine("\n===== Завдання 2. MyStack<T> =====");
var stack = new MyStack<string>();
stack.Push("A");
stack.Push("B");
stack.Push("C");
Console.WriteLine($"Count = {stack.Count}, Peek = {stack.Peek()}");
Console.WriteLine($"Pop = {stack.Pop()}, Pop = {stack.Pop()}, Count = {stack.Count}");
Console.WriteLine($"Вміст (від вершини): {string.Join(", ", stack)}");
try
{
    stack.Pop();
    stack.Pop();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Порожній стек: {ex.Message}");
}

// ===== Завдання 3. Океанаріум з ітератором =====
Console.WriteLine("\n===== Завдання 3. Oceanarium + foreach =====");
var oceanarium = new Oceanarium("Морський світ");
oceanarium.Add(new Shark("Брюс", 4.5, "біла акула"));
oceanarium.Add(new Dolphin("Флиппер", 2.4, 12));
oceanarium.Add(new Octopus("Пауль", 0.9, 8));
oceanarium.Add(new Turtle("Тортила", 1.1, 120));

foreach (SeaCreature creature in oceanarium)
{
    Console.WriteLine(creature);
}
Console.WriteLine("Тільки мешканці довші за 2 м:");
foreach (SeaCreature creature in oceanarium.LongerThan(2))
{
    Console.WriteLine("  " + creature.Name);
}

// ===== Завдання 4. Логіни та паролі співробітників (Dictionary) =====
Console.WriteLine("\n===== Завдання 4. Співробітники =====");
var manager = new EmployeeManager();
manager.Add("ivanenko", "qwerty1");
manager.Add("petrenko", "pass123");

while (true)
{
    Console.WriteLine("\n1. Додати  2. Видалити  3. Змінити логін/пароль  4. Пароль за логіном  5. Усі логіни  0. Вихід");
    Console.Write("Вибір: ");
    string? choice = Console.ReadLine()?.Trim();
    if (choice is null or "0") break;

    try
    {
        switch (choice)
        {
            case "1":
                manager.Add(Ask("Логін: "), Ask("Пароль: "));
                Console.WriteLine("Додано");
                break;
            case "2":
                Console.WriteLine(manager.Remove(Ask("Логін: ")) ? "Видалено" : "Логін не знайдено");
                break;
            case "3":
                string login = Ask("Поточний логін: ");
                string newLogin = Ask("Новий логін (Enter — не змінювати): ");
                string newPassword = Ask("Новий пароль (Enter — не змінювати): ");
                manager.Update(login, newLogin.Length > 0 ? newLogin : null, newPassword.Length > 0 ? newPassword : null);
                Console.WriteLine("Змінено");
                break;
            case "4":
                string? password = manager.GetPassword(Ask("Логін: "));
                Console.WriteLine(password != null ? $"Пароль: {password}" : "Логін не знайдено");
                break;
            case "5":
                Console.WriteLine(string.Join(", ", manager.Logins));
                break;
        }
    }
    catch (Exception ex) when (ex is ArgumentException or KeyNotFoundException)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}

static string Ask(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine()?.Trim() ?? "";
}
