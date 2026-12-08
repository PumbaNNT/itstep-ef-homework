// «Генератор цитат» — клієнт. Отримує цитати, доки користувач не захоче від'єднатися.
using System.Net.Sockets;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
string host = args.Length > 0 ? args[0] : "127.0.0.1";
const int Port = 5002;

using var client = new TcpClient();
try
{
    await client.ConnectAsync(host, Port);
}
catch (SocketException)
{
    Console.WriteLine($"Не вдалося підключитися до {host}:{Port}. Сервер запущено?");
    return;
}

using NetworkStream stream = client.GetStream();
using var reader = new StreamReader(stream, Encoding.UTF8);
using var writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

Console.WriteLine($"Підключено до {host}:{Port}");
int count = 0;
while (true)
{
    Console.Write("\nEnter — нова цитата, q — вийти: ");
    string? input = Console.ReadLine();
    if (input == null || input.Trim().Equals("q", StringComparison.OrdinalIgnoreCase))
    {
        await writer.WriteLineAsync("BYE");
        break;
    }

    await writer.WriteLineAsync("QUOTE");
    string? quote = await reader.ReadLineAsync();
    if (quote == null)
    {
        Console.WriteLine("Сервер закрив з'єднання");
        break;
    }
    count++;
    Console.WriteLine($"Цитата #{count}: {quote}");
}

Console.WriteLine($"Від'єднано. Отримано цитат: {count}");
