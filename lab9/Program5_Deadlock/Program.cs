using System;
using System.Threading;

class Program
{
    static readonly Mutex m1 = new();
    static readonly Mutex m2 = new();

    static void Main()
    {
        Console.WriteLine("=== ЗАПУСК ТЕСТУ: DEADLOCK (Взаємне блокування) ===");
        Console.WriteLine("Програма зараз зависне. Натисніть Ctrl+C для виходу.\n");

        Thread thread1 = new Thread(Thread1Work);
        Thread thread2 = new Thread(Thread2Work);

        thread1.Start();
        thread2.Start();

        thread1.Join();
        thread2.Join();
    }

    static void Thread1Work()
    {
        m1.WaitOne();
        Console.WriteLine("Потік 1: Захопив m1, очікує на m2...");
        Thread.Sleep(500); // Даємо час другому потоку захопити m2

        m2.WaitOne();
        try { Console.WriteLine("Потік 1: Захопив обидва м'ютекси."); }
        finally { m2.ReleaseMutex(); m1.ReleaseMutex(); }
    }

    static void Thread2Work()
    {
        m2.WaitOne();
        Console.WriteLine("Потік 2: Захопив m2, очікує на m1...");
        Thread.Sleep(500); // Даємо час першому потоку захопити m1

        m1.WaitOne();
        try { Console.WriteLine("Потік 2: Захопив обидва м'ютекси."); }
        finally { m1.ReleaseMutex(); m2.ReleaseMutex(); }
    }
}