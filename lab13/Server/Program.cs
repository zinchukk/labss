using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Server
{
    static void Main()
    {
             
      //StartEchoServer();          // Крок 1: Базовий ехо-сервер
            StartMultiClientServer();   // Крок 2: Багатопоточний сервер
    }


    // КРОК 1. БАЗОВИЙ ОБМІН (ECHO-SERVER)
    
    static void StartEchoServer()
    {
        Console.WriteLine("Echo-Server (Крок 1) запущено.");
        TcpListener listener = new TcpListener(IPAddress.Any, 5000);
        listener.Start();

        Console.WriteLine("Очікування підключення клієнта...");
        TcpClient client = listener.AcceptTcpClient();
        Console.WriteLine("Клієнт підключився!");

        using NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];

        try
        {
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            if (bytesRead > 0)
            {
                string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                Console.WriteLine($"Server: received -> {message}");

                // Відправляємо назад із приставкою "Echo: "
                byte[] responseBytes = Encoding.UTF8.GetBytes("Echo: " + message);
                stream.Write(responseBytes, 0, responseBytes.Length);
                stream.Flush();
            }
        }
        catch (Exception ex) when (ex is IOException or SocketException)
        {
            Console.WriteLine("Зв'язок обірвано.");
        }

        client.Close();
        listener.Stop();
        Console.WriteLine("Сервер завершив роботу.");
    }


    // КРОК 2. БАГАТОПОТОЧНИЙ СЕРВЕР

    static void StartMultiClientServer()
    {
        Console.WriteLine("Multi-Client Server (Крок 2) запущено.");
        TcpListener listener = new TcpListener(IPAddress.Any, 5000);
        listener.Start();

        int clientIdCounter = 0;
        Console.WriteLine("Очікування підключень клієнтів у нескінченному циклі...");

        while (true)
        {
            try
            {
                TcpClient client = listener.AcceptTcpClient();
                clientIdCounter++;
                int id = clientIdCounter;

                Console.WriteLine($"[Сервер] Клієнт [{id}] підключився.");

                // Запускаємо обробку кожного клієнта в окремому потоці
                Thread clientThread = new Thread(() => HandleClient(id, client));
                clientThread.Start();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка прийому підключення: {ex.Message}");
                break;
            }
        }

        listener.Stop();
    }

    static void HandleClient(int id, TcpClient client)
    {
        using (client)
        using (NetworkStream stream = client.GetStream())
        {
            byte[] buffer = new byte[1024];

            while (true)
            {
                try
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    
                    // Якщо клієнт закрив сокет коректно, Read поверне 0
                    if (bytesRead == 0) break;

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    // Якщо клієнт надіслав "exit", перериваємо цикл
                    if (message.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"Client [{id}] надіслав 'exit'. Вимикаємо сесію.");
                        break;
                    }

                    Console.WriteLine($"Client [{id}]: {message}");

                    // Відправляємо "Echo: [повідомлення]" назад клієнту
                    byte[] responseBytes = Encoding.UTF8.GetBytes($"Echo: {message}");
                    stream.Write(responseBytes, 0, responseBytes.Length);
                    stream.Flush();
                }
                catch (IOException) { break; } 
                catch (SocketException) { break; } 
                catch (ObjectDisposedException) { break; }
            }
        }

        Console.WriteLine($"[Сервер] З'єднання з Клієнтом [{id}] розірвано або закрито.");
    }
}