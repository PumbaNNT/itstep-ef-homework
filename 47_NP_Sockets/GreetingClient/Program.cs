// Завдання 1. Клієнт: надсилає вітання серверу та показує відповідь
using System.Net;
using System.Net.Sockets;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
string host = args.Length > 0 ? args[0] : "127.0.0.1";
const int Port = 5000;

using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
socket.Connect(IPAddress.Parse(host), Port);

socket.Send(Encoding.UTF8.GetBytes("Привіт, сервер!"));

byte[] buffer = new byte[1024];
int received = socket.Receive(buffer);
var remote = (IPEndPoint)socket.RemoteEndPoint!;
Console.WriteLine($"О {DateTime.Now:HH:mm} від {remote.Address} отримано рядок: {Encoding.UTF8.GetString(buffer, 0, received)}");

socket.Shutdown(SocketShutdown.Both);
