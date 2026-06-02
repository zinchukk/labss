using System;
using System.Threading;

class Program
{
    // Семафор пропускає одночасно лише 2 потоки
    static readonly Semaphore semaphore = new Semaphore(initialCount: 2, maximumCount: 2);

    static void Main()
    {
        Console.WriteLine("=== ЗАПУСК ТЕСТУ: SEMAPHORE (Груповий доступ) ===\n");

        for (int i = 1; i <= 5; i++)
        {
            Thread t = new Thread(Worker);
            t.Start(i);
        }
    }

    static void Worker(object? id)
    {
        Console.WriteLine($"Потік {id}: Спробує зайняти місце в семафорі...");
        semaphore.WaitOne();

        try
        {
            Console.WriteLine($"  [ВХІД] Потік {id} зайшов у критичну секцію.");
            Thread.Sleep(1500); // Імітація роботи 1.5 секунди
            Console.WriteLine($"  [ВИХІД] Потік {id} залишає критичну секцію.");
        }
        finally
        {
            semaphore.Release();
        }
    }
}