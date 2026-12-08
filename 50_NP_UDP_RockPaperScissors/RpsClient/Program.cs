// «Камінь-Ножиці-Папір» — UDP-клієнт.
// Запуск: RpsClient [ім'я] [адреса сервера]
using System.Net;
using System.Net.Sockets;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string name = args.Length > 0 ? args[0] : Ask("Ваше ім'я: ");
string host = args.Length > 1 ? args[1] : "127.0.0.1";
var server = new IPEndPoint(IPAddress.Parse(host), 5003);

using var udp = new UdpClient(0);
await SendAsync($"JOIN {name}");
Console.WriteLine($"Підключення до сервера {server}...");

while (true)
{
    var receiveTask = udp.ReceiveAsync();
    if (await Task.WhenAny(receiveTask, Task.Delay(TimeSpan.FromMinutes(5))) != receiveTask)
    {
        Console.WriteLine("Сервер не відповідає");
        return;
    }
    string message = Encoding.UTF8.GetString(receiveTask.Result.Buffer);
    int space = message.IndexOf(' ');
    string command = space < 0 ? message : message[..space];
    string text = space < 0 ? "" : message[(space + 1)..];

    switch (command)
    {
        case "WAIT":
            Console.WriteLine(text);
            break;
        case "START":
            Console.WriteLine($"\nГру розпочато! Ваш суперник: {text}. Гра з 5 раундів.");
            break;
        case "ROUND":
            Console.WriteLine($"\n--- Раунд {text} ---");
            await SendAsync($"MOVE {AskMove()}");
            Console.WriteLine("Очікуємо хід суперника...");
            break;
        case "RESULT":
            Console.WriteLine(text);
            break;
        case "FINAL":
            Console.WriteLine($"\n=== {text} ===");
            break;
        case "BYE":
            Console.WriteLine("Від'єднано від сервера.");
            return;
    }
}

async Task SendAsync(string message)
{
    byte[] data = Encoding.UTF8.GetBytes(message);
    await udp.SendAsync(data, data.Length, server);
}

static char AskMove()
{
    while (true)
    {
        Console.Write("Ваш вибір: 1 — камінь, 2 — ножиці, 3 — папір: ");
        switch (Console.ReadLine()?.Trim())
        {
            case "1": return 'R';
            case "2": return 'S';
            case "3": return 'P';
            case null: Environment.Exit(0); break;
        }
    }
}

static string Ask(string prompt)
{
    Console.Write(prompt);
    string? value = Console.ReadLine()?.Trim();
    return string.IsNullOrEmpty(value) ? "Гравець" : value;
}
