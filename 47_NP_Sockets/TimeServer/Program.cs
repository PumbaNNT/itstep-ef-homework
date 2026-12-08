// Завдання 2. Сервер повертає поточний час або дату. Після відповіді з'єднання розривається.
// Протокол: клієнт надсилає "TIME" або "DATE".
using System.Net;
using System.Net.Sockets;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
const int Port = 5001;

using var listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
listener.Bind(new IPEndPoint(IPAddress.Any, Port));
listener.Listen(10);
Console.WriteLine($"Сервер часу запущено на порту {Port}");

while (true)
{
    using Socket client = listener.Accept();
    var remote = (IPEndPoint)client.RemoteEndPoint!;

    byte[] buffer = new byte[256];
    int received = client.Receive(buffer);
    string request = Encoding.UTF8.GetString(buffer, 0, received).Trim().ToUpperInvariant();

    string response = request switch
    {
        "TIME" => DateTime.Now.ToString("HH:mm:ss"),
        "DATE" => DateTime.Now.ToString("dd.MM.yyyy"),
        _ => "Невідомий запит"
    };

    Console.WriteLine($"{DateTime.Now:HH:mm:ss} {remote.Address}: {request} -> {response}");
    client.Send(Encoding.UTF8.GetBytes(response));
    client.Shutdown(SocketShutdown.Both); // розриваємо з'єднання
}
