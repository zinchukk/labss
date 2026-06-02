using System;
using System.Diagnostics;
using System.IO.Pipes;
using System.Text;

class Server
{
    static void Main()
    {
        // --- Розкоментуй потрібний крок для тестування ---
        
        // StartSingleDirectionServer();          // Крок 1
        // StartBiDirectionServer();              // Крок 2
        StartBiDirectionMultiMessageServer();  // Крок 3
    }

    // КРОК 1: Односторонній обмін (тільки читання)
    static void StartSingleDirectionServer()
    {
        Console.WriteLine("Server (Крок 1) запущено.");
        using var serverStream = new NamedPipeServerStream("mypipe", PipeDirection.In);
        
        Console.WriteLine("Waiting for client...");
        serverStream.WaitForConnection();
        Console.WriteLine("Client connected.");

        byte[] buffer = new byte[1024];
        int bytesRead = serverStream.Read(buffer, 0, buffer.Length);
        
        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        Console.WriteLine($"Server received: {message}");

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // КРОК 2: Двосторонній обмін (Запит <-> Відповідь)
    static void StartBiDirectionServer()
    {
        Console.WriteLine("Server (Крок 2) запущено.");
        using var serverStream = new NamedPipeServerStream("mypipe", PipeDirection.InOut);
        
        Console.WriteLine("Waiting for client...");
        serverStream.WaitForConnection();
        Console.WriteLine("Client connected.");

        // Читання запиту
        byte[] buffer = new byte[1024];
        int bytesRead = serverStream.Read(buffer, 0, buffer.Length);
        string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        Console.WriteLine($"Server received: {message}");

        // Надсилання відповіді
        byte[] replyBytes = Encoding.UTF8.GetBytes("Hello from server");
        serverStream.Write(replyBytes, 0, replyBytes.Length);
        serverStream.Flush();
        Console.WriteLine("Server sent response.");

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // КРОК 3: Тест продуктивності (Ping-Pong N разів)
    static void StartBiDirectionMultiMessageServer()
    {
        const int N = 100000; // Кількість ітерацій (для початку можна взяти 100 000)
        Console.WriteLine($"Server (Крок 3 - Навантаження {N}) запущено.");
        
        using var serverStream = new NamedPipeServerStream("mypipe", PipeDirection.InOut);
        
        Console.WriteLine("Waiting for client...");
        serverStream.WaitForConnection();
        Console.WriteLine("Client connected. Starting performance test...");

        byte[] buffer = new byte[64];
        byte[] pongBytes = Encoding.UTF8.GetBytes("Pong");

        Stopwatch sw = Stopwatch.StartNew();

        for (int i = 0; i < N; i++)
        {
            // 1. Очікуємо "Ping" від клієнта
            int bytesRead = serverStream.Read(buffer, 0, buffer.Length);
            if (bytesRead == 0) break; // Клієнт відключився

            // 2. Відправляємо "Pong" у відповідь
            serverStream.Write(pongBytes, 0, pongBytes.Length);
        }

        sw.Stop();
        
        Console.WriteLine($"\nТест завершено успішно!");
        Console.WriteLine($"Загальний час обміну для {N} повідомлень: {sw.ElapsedMilliseconds} мс");
        Console.WriteLine($"Середній час одного обміну (запит-відповідь): {(double)sw.Elapsed.TotalMicroseconds / N:F3} мкс");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}