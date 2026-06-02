using System;
using System.Diagnostics;
using System.Threading;

class Program
{
    static int counter;
    // Об'єкт для синхронізації через lock та Monitor
    static readonly object lockObj = new();
    
    // N підібрано так, щоб повільні методи (lock/Monitor) виконувалися понад 5 секунд
    const int N = 200_000_000; 
    // const int N = 100_000; // Використовуйте для швидкого налагодження

    static void Main()
    {
        Console.WriteLine("=== Lab 8: Basic Synchronization ===\n");
        Console.WriteLine($"Кількість ітерацій для кожного потоку (N): {N:N0}\n");

        RunTest("1. No synchronization", IncrementUnsafe);
        RunTest("2. lock", IncrementLock);
        RunTest("3. Monitor.Enter/Exit", IncrementMonitor);
        RunTest("4. Interlocked", IncrementAtomic);
    }

    static void RunTest(string title, Action method)
    {
        Console.WriteLine($"--- Запуск тесту: {title} ---");
        counter = 0; // Скидаємо лічильник перед кожним тестом
        
        Stopwatch sw = Stopwatch.StartNew();
        method();
        sw.Stop();

        long expected = (long)N * 2; // Оскільки працюють 2 потоки
        Console.WriteLine($"Очікувано: {expected:N0}");
        Console.WriteLine($"Реально:   {counter:N0}");
        Console.WriteLine($"Час виконання: {sw.ElapsedMilliseconds} мс\n");
    }

    // --- КРОК 1: Демонстрація Race Condition ---
    static void IncrementUnsafe()
    {
        Thread thread1 = new Thread(IncCounterUnsafe);
        Thread thread2 = new Thread(IncCounterUnsafe);
        thread1.Start(); thread2.Start();
        thread1.Join();  thread2.Join();
    }

    static void IncCounterUnsafe()
    {
        for (int i = 0; i < N; i++)
        {
            counter++;
        }
    }

    // --- КРОК 2: Усунення проблеми через lock ---
    static void IncrementLock()
    {
        Thread thread1 = new Thread(IncCounterLock);
        Thread thread2 = new Thread(IncCounterLock);
        thread1.Start(); thread2.Start();
        thread1.Join();  thread2.Join();
    }

    static void IncCounterLock()
    {
        for (int i = 0; i < N; i++)
        {
            lock (lockObj)
            {
                counter++;
            }
        }
    }

    // --- КРОК 3: Еквівалент через Monitor.Enter/Exit ---
    static void IncrementMonitor()
    {
        Thread thread1 = new Thread(IncCounterMonitor);
        Thread thread2 = new Thread(IncCounterMonitor);
        thread1.Start(); thread2.Start();
        thread1.Join();  thread2.Join();
    }

    static void IncCounterMonitor()
    {
        for (int i = 0; i < N; i++)
        {
            bool lockTaken = false;
            try
            {
                Monitor.Enter(lockObj, ref lockTaken);
                counter++;
            }
            finally
            {
                if (lockTaken)
                {
                    Monitor.Exit(lockObj);
                }
            }
        }
    }

    // --- КРОК 4: Атомарна операція через Interlocked ---
    static void IncrementAtomic()
    {
        Thread thread1 = new Thread(IncCounterAtomic);
        Thread thread2 = new Thread(IncCounterAtomic);
        thread1.Start(); thread2.Start();
        thread1.Join();  thread2.Join();
    }

    static void IncCounterAtomic()
    {
        for (int i = 0; i < N; i++)
        {
            Interlocked.Increment(ref counter);
        }
    }
}