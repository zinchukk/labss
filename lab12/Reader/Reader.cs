using System;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

class Reader
{
    [StructLayout(LayoutKind.Sequential)]
    struct SysInfo
    {
        public long Ticks;
        public long TotalMemory;
    }

    static void Main()
    {
        // --- Розкоментуй той самий крок, що й у Writer ---
        
        // StartSingleDirectionReader(); // Крок 1
        // StartBiDirectionReader();     // Крок 2
         StartStructReader();             // Крок 3
    }

    // Універсальний метод відкриття MemoryMappedFile для Windows/Linux/macOS
    private static MemoryMappedFile OpenSharedMemory(string name, int capacity)
    {
        bool useFile = RuntimeInformation.IsOSPlatform(OSPlatform.OSX) || 
                       RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
        if (useFile)
        {
            string fileName = name.Replace("/", "_").Replace("\\", "_") + ".dat";
            string path = Path.Combine(Path.GetTempPath(), fileName);
            
            var fs = new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
            return MemoryMappedFile.CreateFromFile(fs, null, capacity, MemoryMappedFileAccess.ReadWrite, HandleInheritability.None, false);
        }
        else
        {
            return MemoryMappedFile.OpenExisting(name);
        }
    }

    static void StartSingleDirectionReader()
    {
        const string mapName = "/mmf-lab12";
        const int capacity = 4096;

        Console.WriteLine("Reader (Односторонній) запускається...");

        try
        {
            using var mmf = OpenSharedMemory(mapName, capacity);
            using var accessor = mmf.CreateViewAccessor();

            // Спочатку читаємо довжину рядка
            int length = accessor.ReadInt32(0);
            byte[] buffer = new byte[length];
            
            // Читаємо сам масив байтів
            accessor.ReadArray(4, buffer, 0, length);

            string message = Encoding.UTF8.GetString(buffer);
            Console.WriteLine($"Reader: received → {message}");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Помилка: Спільна пам'ять не створена. Запусти спочатку Writer!");
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    static void StartBiDirectionReader()
    {
        const string mapName = "/mmf-lab12";
        const string mutexName = "/mmf-mutex";
        const int capacity = 4096;

        Console.WriteLine("Reader (Двосторонній з Mutex) запускається...");

        try
        {
            using var mmf = OpenSharedMemory(mapName, capacity);
            using var accessor = mmf.CreateViewAccessor();
            using var mutex = new Mutex(false, mutexName);

            // ЕТАП 1: Очікування та читання повідомлення від Writer
            mutex.WaitOne();
            try
            {
                int length = accessor.ReadInt32(0);
                byte[] buffer = new byte[length];
                accessor.ReadArray(4, buffer, 0, length);

                string message = Encoding.UTF8.GetString(buffer);
                Console.WriteLine($"Reader: received -> {message}");

                // ЕТАП 2: Запис відповіді
                byte[] responseBytes = Encoding.UTF8.GetBytes("Hello from reader");
                accessor.Write(0, responseBytes.Length);
                accessor.WriteArray(4, responseBytes, 0, responseBytes.Length);
                accessor.Flush();
                Console.WriteLine("Reader: response written.");
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Помилка: Спільна пам'ять не знайдена. Запусти спочатку Writer!");
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    static void StartStructReader()
    {
        const string mapName = "/mmf-struct";
        const string mutexName = "/mmf-struct-mutex";
        const int capacity = 1024;

        Console.WriteLine("Reader (Структури) запущено. Очікування даних... Натисніть Ctrl+C для виходу.");

        while (true)
        {
            try
            {
                using var mmf = OpenSharedMemory(mapName, capacity);
                using var accessor = mmf.CreateViewAccessor();
                using var mutex = new Mutex(false, mutexName);

                mutex.WaitOne();
                try
                {
                    SysInfo info;
                    // Зчитуємо структуру з позиції 0
                    accessor.Read(0, out info);

                    DateTime time = new DateTime(info.Ticks);
                    double memoryKb = info.TotalMemory / 1024.0;

                    Console.WriteLine($"Reader: Time: {time.ToLongTimeString()}, Memory: {memoryKb:F1} KB");
                }
                finally
                {
                    mutex.ReleaseMutex();
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Очікування ініціалізації структури у Writer...");
            }

            Thread.Sleep(1000);
        }
    }
}