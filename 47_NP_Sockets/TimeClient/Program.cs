// Завдання 2. Клієнт запитує в сервера час або дату (вибір з клавіатури)
using System.Net;
using System.Net.Sockets;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
string host = args.Length > 0 ? args[0] : "127.0.0.1";
const int Port = 5001;

Console.WriteLine("Що запитати в сервера?");
Console.WriteLine("1 — час");
Console.WriteLine("2 — дату");
Console.Write("Ваш вибір: ");
string request = Console.ReadLine()?.Trim() switch
{
    "1" => "TIME",
    "2" => "DATE",
    _ => ""
};
if (request.Length == 0)
{
    Console.WriteLine("Невірний вибір");
    return;
}

using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
socket.Connect(IPAddress.Parse(host), Port);
socket.Send(Encoding.UTF8.GetBytes(request));

byte[] buffer = new byte[256];
int received = socket.Receive(buffer);
Console.WriteLine($"{(request == "TIME" ? "Час" : "Дата")} на сервері: {Encoding.UTF8.GetString(buffer, 0, received)}");
