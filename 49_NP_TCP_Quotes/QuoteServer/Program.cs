// «Генератор цитат» — TCP-сервер.
// Кожен клієнт обслуговується в окремій задачі, тож одночасно можна підключити багато клієнтів.
// Протокол (рядки UTF-8): клієнт надсилає QUOTE — сервер повертає випадкову цитату; BYE — від'єднання.
// Сервер веде лог: хто підключився, коли, які цитати отримав (консоль + файл connections.log).
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
const int Port = 5002;

string[] quotes =
{
    "Єдиний спосіб робити велику роботу — любити те, що ти робиш. — Стів Джобс",
    "Простота — необхідна умова надійності. — Едсгер Дейкстра",
    "Спочатку розв'яжи задачу, потім пиши код. — Джон Джонсон",
    "Будь-який дурень може написати код, зрозумілий комп'ютеру. Хороші програмісти пишуть код, зрозумілий людям. — Мартін Фаулер",
    "Учітеся, читайте, і чужому научайтесь, й свого не цурайтесь. — Тарас Шевченко",
    "Хто не йде вперед, той іде назад. — Йоганн Вольфганг фон Гете",
    "Помилки — це докази того, що ви намагаєтесь. — Невідомий автор",
    "Talk is cheap. Show me the code. — Лінус Торвальдс",
    "Програми мають писатися для людей, які їх читатимуть, і лише випадково — для машин. — Гарольд Абельсон"
};

var logLock = new object();
var sessions = new ConcurrentDictionary<int, ClientSession>();
int nextId = 0;

void Log(string text)
{
    string line = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {text}";
    lock (logLock)
    {
        Console.WriteLine(line);
        File.AppendAllText("connections.log", line + Environment.NewLine);
    }
}

var listener = new TcpListener(IPAddress.Any, Port);
listener.Start();
Log($"Сервер цитат запущено на порту {Port}");

while (true)
{
    TcpClient client = await listener.AcceptTcpClientAsync();
    int id = Interlocked.Increment(ref nextId);
    _ = Task.Run(() => HandleClientAsync(id, client));
}

async Task HandleClientAsync(int id, TcpClient client)
{
    var endpoint = (IPEndPoint)client.Client.RemoteEndPoint!;
    var session = new ClientSession(id, endpoint.ToString(), DateTime.Now);
    sessions[id] = session;
    Log($"Клієнт #{id} ({session.Address}) підключився. Активних клієнтів: {sessions.Count}");

    try
    {
        using (client)
        using (NetworkStream stream = client.GetStream())
        using (var reader = new StreamReader(stream, Encoding.UTF8))
        using (var writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true })
        {
            string? command;
            while ((command = await reader.ReadLineAsync()) != null)
            {
                command = command.Trim().ToUpperInvariant();
                if (command == "BYE") break;
                if (command != "QUOTE")
                {
                    await writer.WriteLineAsync("Невідома команда. Використовуйте QUOTE або BYE");
                    continue;
                }

                string quote = quotes[Random.Shared.Next(quotes.Length)];
                session.Quotes.Add(quote);
                await writer.WriteLineAsync(quote);
                Log($"Клієнт #{id} отримав цитату: {quote}");
            }
        }
    }
    catch (IOException)
    {
        // клієнт розірвав з'єднання
    }
    finally
    {
        sessions.TryRemove(id, out _);
        var duration = DateTime.Now - session.ConnectedAt;
        Log($"Клієнт #{id} ({session.Address}) від'єднався. Підключений о {session.ConnectedAt:HH:mm:ss}, " +
            $"тривалість {duration:mm\\:ss}, отримано цитат: {session.Quotes.Count}" +
            (session.Quotes.Count > 0 ? Environment.NewLine + "    Набір цитат:" + Environment.NewLine + "    - " +
                string.Join(Environment.NewLine + "    - ", session.Quotes) : ""));
    }
}

record ClientSession(int Id, string Address, DateTime ConnectedAt)
{
    public List<string> Quotes { get; } = new();
}
