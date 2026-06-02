using System;
using System.Threading;

class Program
{
    private static int counter = 0;
    private static readonly Mutex mutex = new();
    private const int N = 5;

    static void Main()
    {
        Console.WriteLine("=== ЧАСТИНА 1: Без синхронізації (Race Condition) ===");
        counter = 0;
        Thread t1 = new Thread(IncrementNoSync);
        Thread t2 = new Thread(IncrementNoSync);
        t1.Start(); t2.Start();
        t1.Join(); t2.Join();
        Console.WriteLine($"Фінальне значення counter (NoSync): {counter}\n");

        Console.WriteLine("=== ЧАСТИНА 2: З використанням Mutex ===");
        counter = 0;
        Thread t3 = new Thread(IncrementWithMutex);
        Thread t4 = new Thread(IncrementWithMutex);
        t3.Start(); t4.Start();
        t3.Join(); t4.Join();
        Console.WriteLine($"Фінальне значення counter (Mutex): {counter}");
    }

    static void IncrementNoSync()
    {
        for (int i = 0; i < N; i++)
        {
            int local = counter;
            Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] зчитав {local}");
            Thread.Sleep(100); // Імітація штучної затримки
            counter = local + 1;
            Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] записав {counter}");
        }
    }

    static void IncrementWithMutex()
    {
        for (int i = 0; i < N; i++)
        {
            mutex.WaitOne(); // Вхід у критичну секцію
            try
            {
                int local = counter;
                Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] (Mutex) зчитав {local}");
                Thread.Sleep(100);
                counter = local + 1;
                Console.WriteLine($"[{Thread.CurrentThread.ManagedThreadId}] (Mutex) записав {counter}");
            }
            finally
            {
                mutex.ReleaseMutex(); // Вихід із критичної секції
            }
        }
    }
}