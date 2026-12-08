// Системне програмування. Паралельне програмування: бібліотека TPL (клас Task)
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Task1();
Task2();
Task3(from: 1000, to: 2000);
Task4();
Task5();

// Завдання 1: поточні дата і час, запуск Task трьома способами
static void Task1()
{
    Header("Завдання 1. Три способи запуску Task");
    static void ShowNow(string way) =>
        Console.WriteLine($"{way,-22}: {DateTime.Now:dd.MM.yyyy HH:mm:ss.fff} (потік {Environment.CurrentManagedThreadId})");

    var t1 = new Task(() => ShowNow("Task.Start"));
    t1.Start();
    t1.Wait();

    var t2 = Task.Factory.StartNew(() => ShowNow("Task.Factory.StartNew"));
    t2.Wait();

    var t3 = Task.Run(() => ShowNow("Task.Run"));
    t3.Wait();
}

// Завдання 2: прості числа від 0 до 1000, основний потік чекає завершення
static void Task2()
{
    Header("Завдання 2. Прості числа від 0 до 1000");
    var task = Task.Run(() =>
    {
        var primes = Enumerable.Range(0, 1001).Where(IsPrime);
        Console.WriteLine(string.Join(" ", primes));
    });
    task.Wait();
}

// Завдання 3: межі передаються в задачу, після завершення виводиться кількість
static void Task3(int from, int to)
{
    Header($"Завдання 3. Прості числа від {from} до {to}");
    Task<int> task = Task.Run(() =>
    {
        var primes = Enumerable.Range(from, to - from + 1).Where(IsPrime).ToList();
        Console.WriteLine(string.Join(" ", primes));
        return primes.Count;
    });
    task.Wait();
    Console.WriteLine($"Кількість простих чисел: {task.Result}");
}

// Завдання 4: мінімум, максимум, середнє, сума — масив Task
static void Task4()
{
    Header("Завдання 4. Масив Task");
    var random = new Random(42);
    int[] numbers = Enumerable.Range(0, 20).Select(_ => random.Next(1, 100)).ToArray();
    Console.WriteLine("Масив: " + string.Join(", ", numbers));

    Task<double>[] tasks =
    {
        Task.Run(() => (double)numbers.Min()),
        Task.Run(() => (double)numbers.Max()),
        Task.Run(() => numbers.Average()),
        Task.Run(() => (double)numbers.Sum())
    };
    Task.WaitAll(tasks);

    Console.WriteLine($"Мінімум: {tasks[0].Result}");
    Console.WriteLine($"Максимум: {tasks[1].Result}");
    Console.WriteLine($"Середнє: {tasks[2].Result:F2}");
    Console.WriteLine($"Сума: {tasks[3].Result}");
}

// Завдання 5: continuation tasks — видалення дублікатів -> сортування -> бінарний пошук
static void Task5()
{
    Header("Завдання 5. Continuation tasks");
    int[] array = { 5, 3, 9, 3, 1, 9, 7, 5, 12, 1, 8 };
    int target = 8;
    Console.WriteLine("Початковий масив: " + string.Join(", ", array));

    var chain = Task.Run(() =>
        {
            int[] unique = array.Distinct().ToArray();
            Console.WriteLine("Без дублікатів:   " + string.Join(", ", unique));
            return unique;
        })
        .ContinueWith(previous =>
        {
            int[] sorted = previous.Result.OrderBy(x => x).ToArray();
            Console.WriteLine("Відсортований:    " + string.Join(", ", sorted));
            return sorted;
        })
        .ContinueWith(previous =>
        {
            int index = BinarySearch(previous.Result, target);
            Console.WriteLine(index >= 0
                ? $"Бінарний пошук: число {target} знайдено на позиції {index}"
                : $"Бінарний пошук: число {target} не знайдено");
        });

    chain.Wait();
}

static int BinarySearch(int[] sorted, int value)
{
    int left = 0, right = sorted.Length - 1;
    while (left <= right)
    {
        int middle = left + (right - left) / 2;
        if (sorted[middle] == value) return middle;
        if (sorted[middle] < value) left = middle + 1;
        else right = middle - 1;
    }
    return -1;
}

static bool IsPrime(int n)
{
    if (n < 2) return false;
    for (int i = 2; i * i <= n; i++)
        if (n % i == 0) return false;
    return true;
}

static void Header(string title)
{
    Console.WriteLine();
    Console.WriteLine($"===== {title} =====");
}
