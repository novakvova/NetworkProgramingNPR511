// See https://aka.ms/new-console-template for more information

using System.Net;
using System.Net.Sockets;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("-- Сервер для отримання повідомлень --");

var hostName = Dns.GetHostName();
Console.WriteLine($"Мій хост: {hostName}");

//Хочу визначити адресу нашого ПК
var localhost = await Dns.GetHostEntryAsync(hostName);
var i = 0;

Console.WriteLine("Оберіть IP адресу на якому буде працювати сервер:");
foreach(IPAddress ip in localhost.AddressList)
{
    Console.WriteLine($"{++i}.{ip}");
}
Console.Write("->_");
int numIP = int.Parse(Console.ReadLine());

var serverIP = localhost.AddressList[numIP - 1];

//port - це номер, по якому можна звератися до сервера.
//на 1 ПК - може бути декілька портів по 1 IP адресі
//Наприклад для http - порт - 80, https - 443
int serverPort = 1089; //Порт сервера - де працює наша програма

Console.Title = $"{serverIP}:{serverPort}";

//Ми робимо Socket - це інтерфейс, яка дозволяє спілкуватися в мережі
//Якщо ми маємо Socket - то ми можемо відпрвляти повідомлення та їх отримувати
//Є 2 типи сокетів - Server - Той, що очікує запитів, Client - що відпрвляє запити
//EndPoint - це кінцева точка по якій будуть відбуватися запити
IPEndPoint iPEndPoint = new IPEndPoint(serverIP, serverPort);
//мережа IP v4
Socket server = new Socket(AddressFamily.InterNetwork,
    SocketType.Stream, ProtocolType.Tcp);
try
{
    //Прив'язуємо сервер до кінцевої точки
    server.Bind(iPEndPoint);
    //Встановлюємо чергу на запити на сервер
    server.Listen(1000);
    while (true) //Цикл у якому сервер очікує запитів від клієнтів
    {
        Console.WriteLine("-- Сервер очікує запитів --");
        //Якщо клієнт відправити запит на сервер він буде оброблятися
        //у методі Accept()
        //client - це програма, яка присла запит - якусь інформацію
        Socket client = server.Accept();
        Console.WriteLine($"До нас постука {client.RemoteEndPoint}");
        //Можемо прочитати інформацію від клієнта
        int bytes = 0;//кількість байтів, які ми отримуємо від клієнта
        byte[] buffer = new byte[1024]; //буфер для даних
        do
        {
            bytes = client.Receive(buffer); //Отримуємо байти від клієнта
            var str = Encoding.UTF8.GetString(buffer); //байти у рядок
            Console.WriteLine($"Повідомлення: `{str}`");
        } while (client.Available > 0); //поки не прочитаємо усе
        //Ми можемо клієнту надіслати відповідь,
        //по тому сокету, що на надійшов
        string msg = $"Вам 12 балів. Ви крутий - молодець. 👍. {DateTime.Now}";
        buffer = Encoding.UTF8.GetBytes(msg);
        client.Send(buffer); //надсилаємо байти назад
        client.Shutdown(SocketShutdown.Both); //закриваю з'єднання
        client.Close(); //звільняю ресурси
    }
}
catch(Exception ex)
{
    Console.WriteLine("Сталася халепа - " + ex.Message);
}
Console.ReadKey();