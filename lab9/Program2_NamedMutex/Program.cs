using System;
using System.Threading;

class Program
{
    static void Main()
    {
        int pid = Environment.ProcessId;
        Console.WriteLine($"Процес [PID: {pid}] запущено. Спроба створення/захоплення іменованого Mutex...");

        // Створюємо глобальний м'ютекс у ядрі ОС
        using Mutex namedMutex = new Mutex(false, "Global\\MyNamedMutex");

        Console.WriteLine($"Процес [PID: {pid}] очікує дозволу на вхід у критичну секцію...");
        namedMutex.WaitOne();

        try
        {
            Console.WriteLine($"\n[УСПІХ] Процес [PID: {pid}] зайшов у критичну секцію ресурсу.");
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"  Процес [PID: {pid}] виконує роботу: крок {i}/5...");
                Thread.Sleep(1000); // 5 ітерацій по 1 секунді
            }
            Console.WriteLine($"Процес [PID: {pid}] завершив роботу у критичній секції.\n");
        }
        finally
        {
            namedMutex.ReleaseMutex();
            Console.WriteLine($"Процес [PID: {pid}] звільнив Mutex і закривається.");
        }
    }
}