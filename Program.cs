using System;
using System.Net;
using System.Net.Sockets;

public class Program
{
    static void Main(string[] args)
    {
        //TcpListener это методо который используется для прослушивания входящих сетевых подключений по протоколу TCP.
        TcpListener listener = new TcpListener(IPAddress.Any, 80); //IPAddress.Any позволяет принимать подключения на всех сетевых интерфейсах машины, а 80 это стандартный порт для HTTP.
        listener.Start();

        while (true)
        {
            var client = listener.AcceptTcpClient(); //AcceptTcpClient ожидает входящее подключение и возвращает объект TcpClient, представляющий это подключение.
            using var stream = client.GetStream(); //GetStream возвращает сетевой поток для чтения и записи данных.
            using var reader = new StreamReader(stream); //streamreader читает поток байтов и преобразует их в символы.
            using var writer = new StreamWriter(stream); //streamwriter записывает символы в поток байтов
            {
                for (string line = null; line != string.Empty; line = reader.ReadLine())
                {
                    Console.WriteLine(line);
                }
                writer.WriteLine("Hello from server");
            }
        }

    }
}

