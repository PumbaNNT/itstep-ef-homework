// «Камінь-Ножиці-Папір» — UDP-сервер для двох гравців.
// Протокол (текстові датаграми UTF-8):
//   клієнт -> сервер:  JOIN <ім'я> | MOVE <R|P|S>
//   сервер -> клієнт:  WAIT <текст> | START <суперник> | ROUND <n> | RESULT <текст> | FINAL <текст> | BYE
// Гра складається з 5 раундів. Після завершення сервер надсилає BYE, клієнти від'єднуються,
// а сервер чекає на наступну пару гравців.
using System.Net;
using System.Net.Sockets;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
const int Port = 5003;
const int Rounds = 5;

using var udp = new UdpClient(Port);
if (OperatingSystem.IsWindows())
{
    // SIO_UDP_CONNRESET: інакше Windows кидає виняток на ReceiveAsync, якщо клієнт закрився раніше
    const int SioUdpConnReset = -1744830452;
    udp.Client.IOControl(SioUdpConnReset, new byte[] { 0 }, null);
}
Console.WriteLine($"UDP-сервер гри запущено на порту {Port}");

while (true)
{
    await PlayGameAsync();
}

async Task PlayGameAsync()
{
    var players = new List<Player>();

    // 1. Очікуємо двох гравців
    while (players.Count < 2)
    {
        var (from, message) = await ReceiveAsync();
        if (!message.StartsWith("JOIN ")) continue;
        if (players.Any(p => p.EndPoint.Equals(from))) continue;

        var player = new Player(from, message[5..].Trim());
        players.Add(player);
        Console.WriteLine($"{DateTime.Now:HH:mm:ss} Гравець {player.Name} ({from}) приєднався");
        if (players.Count == 1) await SendAsync(player, "WAIT Очікуємо на другого гравця...");
    }

    await SendAsync(players[0], $"START {players[1].Name}");
    await SendAsync(players[1], $"START {players[0].Name}");
    Console.WriteLine($"Гра: {players[0].Name} vs {players[1].Name}");

    // 2. П'ять раундів
    for (int round = 1; round <= Rounds; round++)
    {
        foreach (var p in players)
        {
            p.Move = null;
            await SendAsync(p, $"ROUND {round}");
        }

        // гравці обирають фігуру одночасно — чекаємо ходи обох
        while (players.Any(p => p.Move == null))
        {
            var (from, message) = await ReceiveAsync();
            var player = players.FirstOrDefault(p => p.EndPoint.Equals(from));
            if (player == null || !message.StartsWith("MOVE ")) continue;
            char move = char.ToUpperInvariant(message[5..].Trim().FirstOrDefault());
            if ("RPS".Contains(move)) player.Move = move;
        }

        Player a = players[0], b = players[1];
        int outcome = Compare(a.Move!.Value, b.Move!.Value);
        if (outcome > 0) a.Score++;
        else if (outcome < 0) b.Score++;

        Console.WriteLine($"Раунд {round}: {a.Name} {Name(a.Move.Value)} — {Name(b.Move.Value)} {b.Name} => {a.Score}:{b.Score}");
        await SendAsync(a, $"RESULT {RoundText(round, a, b, outcome)}");
        await SendAsync(b, $"RESULT {RoundText(round, b, a, -outcome)}");
    }

    // 3. Підсумок і від'єднання
    foreach (var (me, rival) in new[] { (players[0], players[1]), (players[1], players[0]) })
    {
        string verdict = me.Score > rival.Score ? "Ви перемогли!" : me.Score < rival.Score ? "Ви програли." : "Нічия!";
        await SendAsync(me, $"FINAL Рахунок {me.Score}:{rival.Score}. {verdict}");
        await SendAsync(me, "BYE");
    }
    Console.WriteLine($"Гру завершено. {players[0].Name} {players[0].Score}:{players[1].Score} {players[1].Name}\n");
}

static string RoundText(int round, Player me, Player rival, int outcome)
{
    string result = outcome > 0 ? "ви виграли раунд" : outcome < 0 ? "ви програли раунд" : "нічия";
    return $"Раунд {round}: ви — {Name(me.Move!.Value)}, {rival.Name} — {Name(rival.Move!.Value)}: {result}. Рахунок {me.Score}:{rival.Score}";
}

// 1 — перший виграв, -1 — другий, 0 — нічия
static int Compare(char a, char b)
{
    if (a == b) return 0;
    return (a, b) is ('R', 'S') or ('S', 'P') or ('P', 'R') ? 1 : -1;
}

static string Name(char move) => move switch { 'R' => "камінь", 'P' => "папір", 'S' => "ножиці", _ => "?" };

async Task<(IPEndPoint from, string message)> ReceiveAsync()
{
    UdpReceiveResult result = await udp.ReceiveAsync();
    return (result.RemoteEndPoint, Encoding.UTF8.GetString(result.Buffer));
}

async Task SendAsync(Player player, string message)
{
    byte[] data = Encoding.UTF8.GetBytes(message);
    await udp.SendAsync(data, data.Length, player.EndPoint);
}

class Player(IPEndPoint endPoint, string name)
{
    public IPEndPoint EndPoint { get; } = endPoint;
    public string Name { get; } = name;
    public char? Move { get; set; }
    public int Score { get; set; }
}
