// Завдання 1. Сервер: отримує вітання від клієнта і відповідає
using System.Net;
using System.Net.Sockets;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
const int Port = 5000;

using var listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
listener.Bind(new IPEndPoint(IPAddress.Any, Port));
listener.Listen(10);
Console.WriteLine($"Сервер запущено на порту {Port}. Очікування клієнтів...");

while (true)
{
    using Socket client = listener.Accept();
    var remote = (IPEndPoint)client.RemoteEndPoint!;

    byte[] buffer = new byte[1024];
    int received = client.Receive(buffer);
    string message = Encoding.UTF8.GetString(buffer, 0, received);
    Console.WriteLine($"О {DateTime.Now:HH:mm} від {remote.Address} отримано рядок: {message}");

    client.Send(Encoding.UTF8.GetBytes("Привіт, клієнт!"));
    client.Shutdown(SocketShutdown.Both);
}
