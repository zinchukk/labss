using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Client
{
    static void Main()
    {
             
      //StartEchoClient();       // Крок 1: Базовий ехо-клієнт
          StartMultiClient();      // Крок 2: Інтерактивний багатопоточний клієнт
    }

    // КРОК 1. БАЗОВИЙ ОБМІН (одне повідомлення)

    static void StartEchoClient()
    {
        Console.WriteLine("Echo-Client (Крок 1) запускається...");
        try
        {
            TcpClient client = new TcpClient("127.0.0.1", 5000);
            Console.WriteLine("Підключено до сервера.");

            using NetworkStream stream = client.GetStream();
            
            // Відправляємо повідомлення
            string msg = "Hello from client";
            byte[] messageBytes = Encoding.UTF8.GetBytes(msg);
            stream.Write(messageBytes, 0, messageBytes.Length);
            stream.Flush();

            // Читаємо відповідь
            byte[] buffer = new byte[1024];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            Console.WriteLine($"Client received: {response}");
            client.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}. Переконайся, що сервер запущений.");
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }


    // КРОК 2. БАГАТОПОТОЧНИЙ КЛІЄНТ (Цикл введення)

    static void StartMultiClient()
    {
        Console.WriteLine("Multi-Client (Крок 2) запускається...");
        try
        {
            TcpClient client = new TcpClient("127.0.0.1", 5000);
            Console.WriteLine("Підключено до сервера. Вводь повідомлення (або 'exit' для виходу):");

            NetworkStream stream = client.GetStream();

            // Створюємо та запускаємо фоновий потік для постійного прослуховування відповідей сервера
            Thread receiveThread = new Thread(() => ReadResponses(stream));
            receiveThread.IsBackground = true; // Робимо фоновим, щоб закривався разом із програмою
            receiveThread.Start();

            // Головний потік займається тільки зчитуванням з консолі та відправкою
            while (true)
            {
                string? input = Console.ReadLine();
                if (string.IsNullOrEmpty(input)) continue;

                byte[] messageBytes = Encoding.UTF8.GetBytes(input);
                stream.Write(messageBytes, 0, messageBytes.Length);
                stream.Flush();

                if (input.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }
            }

            client.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }

        Console.WriteLine("Роботу клієнта завершено. Натисни будь-яку клавішу...");
        Console.ReadKey();
    }

    // Метод для фонового читання відповідей ехо-сервера
    static void ReadResponses(NetworkStream stream)
    {
        byte[] buffer = new byte[1024];
        while (true)
        {
            try
            {
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                if (bytesRead == 0)
                {
                    Console.WriteLine("\n[Повідомлення] Сервер закрив з'єднання.");
                    break;
                }

                string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                Console.WriteLine($"\n[Отримано] {response}");
                Console.Write("> "); // Імітація рядка введення для зручності
            }
            catch (Exception)
            {
                // Якщо потік закрито (наприклад, написали 'exit'), просто виходимо з циклу
                break;
            }
        }
    }
}