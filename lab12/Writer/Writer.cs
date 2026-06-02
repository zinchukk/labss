using System;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

class Writer
{
    [StructLayout(LayoutKind.Sequential)]
    struct SysInfo
    {
        public long Ticks; 
        public long TotalMemory; 
    }

    static void Main()
    {
        // --- Розкоментуй потрібний крок для тестування ---
        
        // StartSingleDirectionWriter(); // Крок 1
        // StartBiDirectionWriter();     // Крок 2
         StartStructWriter();             // Крок 3
    }

    // Універсальний метод створення MemoryMappedFile для Windows/Linux/macOS
    private static MemoryMappedFile CreateSharedMemory(string name, int capacity)
    {
        bool useFile = RuntimeInformation.IsOSPlatform(OSPlatform.OSX) || 
                       RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
        if (useFile)
        {
            // Очищаємо ім'я від похилих рисок для коректного імені файлу
            string fileName = name.Replace("/", "_").Replace("\\", "_") + ".dat";
            string path = Path.Combine(Path.GetTempPath(), fileName);
            
            var fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite);
            fs.SetLength(capacity);
            return MemoryMappedFile.CreateFromFile(fs, null, capacity, MemoryMappedFileAccess.ReadWrite, HandleInheritability.None, false);
        }
        else
        {
            return MemoryMappedFile.CreateOrOpen(name, capacity);
        }
    }

    static void StartSingleDirectionWriter()
    {
        const string mapName = "/mmf-lab12";
        const int capacity = 4096;

        Console.WriteLine("Writer (Односторонній) запущено...");

        using var mmf = CreateSharedMemory(mapName, capacity);
        using var accessor = mmf.CreateViewAccessor();

        byte[] messageBytes = Encoding.UTF8.GetBytes("Hello from writer");
        
        // Записуємо довжину в позицію 0, а сам масив — з позиції 4
        accessor.Write(0, messageBytes.Length);
        accessor.WriteArray(4, messageBytes, 0, messageBytes.Length);
        accessor.Flush();

        Console.WriteLine("Writer: message written.");
        Console.WriteLine("Press any key to exit (keep open until Reader runs)...");
        Console.ReadKey();
    }

    static void StartBiDirectionWriter()
    {
        const string mapName = "/mmf-lab12"; // Згідно із завданням Крок 2 пункт 1
        const string mutexName = "/mmf-mutex";
        const int capacity = 4096;

        Console.WriteLine("Writer (Двосторонній з Mutex) запущено...");

        using var mmf = CreateSharedMemory(mapName, capacity);
        using var accessor = mmf.CreateViewAccessor();
        using var mutex = new Mutex(false, mutexName);

        // ЕТАП 1: Запис повідомлення
        mutex.WaitOne();
        try
        {
            byte[] messageBytes = Encoding.UTF8.GetBytes("Hello from writer");
            accessor.Write(0, messageBytes.Length);
            accessor.WriteArray(4, messageBytes, 0, messageBytes.Length);
            accessor.Flush();
            Console.WriteLine("Writer: message written.");
        }
        finally
        {
            mutex.ReleaseMutex();
        }

        // Даємо час користувачу запустити другий процес
        Console.WriteLine("Очікування відповіді від Reader (пауза 5 секунд)...");
        Thread.Sleep(5000);

        // ЕТАП 2: Читання відповіді
        mutex.WaitOne();
        try
        {
            int length = accessor.ReadInt32(0);
            byte[] buffer = new byte[length];
            accessor.ReadArray(4, buffer, 0, length);

            string response = Encoding.UTF8.GetString(buffer);
            Console.WriteLine($"Writer: received -> {response}");
        }
        finally
        {
            mutex.ReleaseMutex();
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    static void StartStructWriter()
    {
        const string mapName = "/mmf-struct";
        const string mutexName = "/mmf-struct-mutex";
        const int capacity = 1024;

        Console.WriteLine("Writer (Структури) запущено. Натисніть Ctrl+C для виходу.");

        using var mmf = CreateSharedMemory(mapName, capacity);
        using var accessor = mmf.CreateViewAccessor();
        using var mutex = new Mutex(false, mutexName);

        while (true)
        {
            mutex.WaitOne();
            try
            {
                SysInfo info = new SysInfo
                {
                    Ticks = DateTime.Now.Ticks,
                    TotalMemory = GC.GetTotalMemory(false)
                };

                // Записуємо всю структуру в нульову позицію
                accessor.Write(0, ref info);
                accessor.Flush();
                Console.WriteLine($"Writer: Записано токен часу. Пам'ять: {info.TotalMemory / 1024.0:F1} KB");
            }
            finally
            {
                mutex.ReleaseMutex();
            }

            Thread.Sleep(1000);
        }
    }
}