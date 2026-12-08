// SP - Threads
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("===== Threads =====");
    Console.WriteLine("1. Потік виводить числа від 0 до 50");
    Console.WriteLine("2. Потік виводить числа з діапазону користувача");
    Console.WriteLine("3. Кілька потоків, діапазон і кількість потоків задає користувач");
    Console.WriteLine("4. Максимум / мінімум / середнє для 10000 чисел (окремий потік на кожну задачу)");
    Console.WriteLine("5. Завдання 4 + потік, що виводить набір чисел");
    Console.WriteLine("0. Вихід");
    Console.Write("Ваш вибір: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1": Task1(); break;
        case "2": Task2(); break;
        case "3": Task3(); break;
        case "4": Task4(printNumbers: false); break;
        case "5": Task4(printNumbers: true); break;
        case "0": case null: return;
        default: Console.WriteLine("Невідомий пункт меню"); break;
    }
}

// Завдання 1: потік відображає числа від 0 до 50
static void Task1()
{
    var thread = new Thread(() => PrintRange(0, 50));
    thread.Start();
    thread.Join();
}

// Завдання 2: межі діапазону визначає користувач
static void Task2()
{
    var (from, to) = ReadRange();
    var thread = new Thread(() => PrintRange(from, to));
    thread.Start();
    thread.Join();
}

// Завдання 3: користувач обирає кількість потоків та діапазон
static void Task3()
{
    var (from, to) = ReadRange();
    int count = ReadInt("Кількість потоків: ", min: 1, max: 64);

    var threads = new List<Thread>();
    for (int i = 0; i < count; i++)
    {
        var thread = new Thread(() => PrintRange(from, to)) { Name = $"Потік {i + 1}" };
        threads.Add(thread);
    }
    threads.ForEach(t => t.Start());
    threads.ForEach(t => t.Join());
}

// Завдання 4 / 5: окремий потік для максимуму, мінімуму та середнього
static void Task4(bool printNumbers)
{
    var random = new Random();
    int[] numbers = Enumerable.Range(0, 10_000).Select(_ => random.Next(-100_000, 100_001)).ToArray();

    int max = 0, min = 0;
    double average = 0;

    var threads = new List<Thread>
    {
        new(() => max = numbers.Max()) { Name = "Max" },
        new(() => min = numbers.Min()) { Name = "Min" },
        new(() => average = numbers.Average()) { Name = "Average" }
    };

    if (printNumbers)
    {
        // Завдання 5: ще один потік виводить набір чисел
        threads.Add(new Thread(() =>
        {
            var sb = new StringBuilder();
            for (int i = 0; i < numbers.Length; i++)
            {
                sb.Append(numbers[i]).Append(i % 10 == 9 ? '\n' : '\t');
            }
            Console.WriteLine(sb.ToString());
        }) { Name = "Print" });
    }

    threads.ForEach(t => t.Start());
    threads.ForEach(t => t.Join());

    Console.WriteLine($"Кількість елементів: {numbers.Length}");
    Console.WriteLine($"Максимум: {max}");
    Console.WriteLine($"Мінімум: {min}");
    Console.WriteLine($"Середнє арифметичне: {average:F2}");
}

static void PrintRange(int from, int to)
{
    string name = Thread.CurrentThread.Name ?? $"Потік #{Environment.CurrentManagedThreadId}";
    for (int i = from; i <= to; i++)
    {
        Console.WriteLine($"[{name}] {i}");
    }
}

static (int from, int to) ReadRange()
{
    int from = ReadInt("Початок діапазону: ");
    int to = ReadInt("Кінець діапазону: ");
    return from <= to ? (from, to) : (to, from);
}

static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
{
    while (true)
    {
        Console.Write(prompt);
        string? line = Console.ReadLine();
        if (line == null) Environment.Exit(0);
        if (int.TryParse(line, out int value) && value >= min && value <= max) return value;
        Console.WriteLine($"Введіть ціле число від {min} до {max}");
    }
}
