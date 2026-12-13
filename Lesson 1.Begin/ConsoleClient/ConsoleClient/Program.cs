// See https://aka.ms/new-console-template for more information
using System.Net;
using System.Net.Sockets;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Вкажіть IP сервера:");
Console.Write("->_");
var ip = IPAddress.Parse(Console.ReadLine());

Console.WriteLine("Вкажіть PORT сервера:");
Console.Write("->_");
var port = int.Parse(Console.ReadLine());

//Тут будемо вводити текст, який хочемо надіслати серверу
Console.WriteLine("Напишіть текст повідомлення:");
string text = Console.ReadLine();
try
{
    //вказуємо куди посилаємо запит
    var endPoint = new IPEndPoint(ip, port);
    Socket clientConnection = new Socket(AddressFamily.InterNetwork,
        SocketType.Stream, ProtocolType.Tcp);
    //підключається до нашого сервера
    clientConnection.Connect(endPoint);
    //Робимо дані для відправки на сервер
    var data = Encoding.UTF8.GetBytes(text);
    clientConnection.Send(data);//відправляємо дані на сервер
    //Можемо отримати дані від сервера назад
    var responseBytes = new byte[1024]; //тут буде відповідь від сервера
    int bytes = 0; //кількість байт, що отримуємо
    do
    {
        bytes = clientConnection.Receive(responseBytes); // читаємо дані дві сервера
        string str = Encoding.UTF8.GetString(responseBytes); // декодую відповідь
        Console.WriteLine($"Сервер сказа: {str}");//виводу дану відповідь
    } while (clientConnection.Available > 0); //доки не прочитаємо усю відповідь
}
catch(Exception ex)
{
    Console.WriteLine("Щось пішло не так: "+ ex.Message);
}
