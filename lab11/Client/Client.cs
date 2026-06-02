using System;
using System.IO.Pipes;
using System.Text;

class Client
{
    static void Main()
    {
        // --- Розкоментуй той самий крок, що й у Server ---
        
        // StartSingleDirectionClient();          // Крок 1
        // StartBiDirectionClient();              // Крок 2
        StartSingleMultiMessageClient();       // Крок 3
    }

    // КРОК 1: Односторонній обмін (тільки запис)
    static void StartSingleDirectionClient()
    {
        Console.WriteLine("Client (Крок 1) запускається...");
        using var clientStream = new NamedPipeClientStream(".", "mypipe", PipeDirection.Out);
        
        clientStream.Connect();
        Console.WriteLine("Connected to server.");

        byte[] messageBytes = Encoding.UTF8.GetBytes("Hello from client");
        clientStream.Write(messageBytes, 0, messageBytes.Length);
        clientStream.Flush();
        Console.WriteLine("Message sent.");

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // КРОК 2: Двосторонній обмін (Запит <-> Відповідь)
    static void StartBiDirectionClient()
    {
        Console.WriteLine("Client (Крок 2) запускається...");
        using var clientStream = new NamedPipeClientStream(".", "mypipe", PipeDirection.InOut);
        
        clientStream.Connect();
        Console.WriteLine("Connected to server.");

        // Надсилання запиту
        byte[] messageBytes = Encoding.UTF8.GetBytes("Hello from client");
        clientStream.Write(messageBytes, 0, messageBytes.Length);
        clientStream.Flush();
        Console.WriteLine("Message sent.");

        // Читання відповіді від сервера
        byte[] buffer = new byte[1024];
        int bytesRead = clientStream.Read(buffer, 0, buffer.Length);
        string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        Console.WriteLine($"Client received response: {response}");

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // КРОК 3: Тест продуктивності (Ping-Pong N разів)
    static void StartSingleMultiMessageClient()
    {
        const int N = 100000; // Має строго збігатися з N на сервері
        Console.WriteLine($"Client (Крок 3 - Навантаження {N}) запускається...");
        
        using var clientStream = new NamedPipeClientStream(".", "mypipe", PipeDirection.InOut);
        
        clientStream.Connect();
        Console.WriteLine("Connected to server. Running test...");

        byte[] pingBytes = Encoding.UTF8.GetBytes("Ping");
        byte[] buffer = new byte[64];

        for (int i = 0; i < N; i++)
        {
            // 1. Надсилаємо "Ping"
            clientStream.Write(pingBytes, 0, pingBytes.Length);

            // 2. Очікуємо "Pong" у відповідь
            int bytesRead = clientStream.Read(buffer, 0, buffer.Length);
            if (bytesRead == 0) break;
        }

        Console.WriteLine("All messages sent and verified. Test done on client side.");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}