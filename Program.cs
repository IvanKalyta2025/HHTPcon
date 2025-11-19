using System;
using System.Net;
using System.Net.Sockets;

public class Program
{
    public void Main(string[] args)
    {
        //TcpListener это методо который используется для прослушивания входящих сетевых подключений по протоколу TCP.
        TcpListener listener = new TcpListener(IPAddress.Any, 80); //IPAddress.Any позволяет принимать подключения на всех сетевых интерфейсах машины, а 80 это стандартный порт для HTTP.
        listener.Start();

        var client = listener.AcceptTcpClient(); //AcceptTcpClient ожидает входящее подключение и возвращает объект TcpClient, представляющий это подключение.
        using var stream = client.GetStream(); //GetStream возвращает сетевой поток для чтения и записи данных.
        using var reader = new StreamReader(stream); //streamreader читает поток байтов и преобразует их в символы.
        {
            for (var line = ""; line != null; line = reader.ReadLine())
            {
                Console.WriteLine(line);
            }
        }

    }
}