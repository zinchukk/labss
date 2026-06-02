using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Лабораторна робота №6: Пул потоків та TPL");

        // 1. Ініціалізація даних (15 мільйонів елементів)
        int size = 15_000_000;
        double[] array = new double[size];
        Random rnd = new Random();
        for (int i = 0; i < size; i++)
        {
            array[i] = rnd.NextDouble() * 10;
        }

        // Розбиваємо масив на 3 рівні частини
        int third = size / 3;

        // Прогрів JIT-компілятора (для точності вимірювань Stopwatch)
        _ = array.Take(1000).Sum();

    
        // ТЕСТ 1: Послідовне виконання
       
        Console.WriteLine("\n[1] Запуск послідовного обчислення...");
        Stopwatch swSequential = Stopwatch.StartNew();
        
        double seqSum1 = SumSegment(array, 0, third);
        double seqSum2 = SumSegment(array, third, third * 2);
        double seqSum3 = SumSegment(array, third * 2, size);
        double totalSequentialSum = seqSum1 + seqSum2 + seqSum3;
        
        swSequential.Stop();
        Console.WriteLine($"Послідовна сума: {totalSequentialSum:F2}");
        Console.WriteLine($"Час послідовно: {swSequential.ElapsedMilliseconds} мс");


        // ТЕСТ 2: Паралельне виконання за допомогою TPL (Task)
    
        Console.WriteLine("\n[2] Запуск паралельного обчислення через TPL (Task)...");
        Stopwatch swTpl = Stopwatch.StartNew();

        Task<double> task1 = Task.Run(() => 
        {
            Console.WriteLine($"Task 1 працює на потоці ID: {Environment.CurrentManagedThreadId}");
            return SumSegment(array, 0, third);
        });

        Task<double> task2 = Task.Run(() => 
        {
            Console.WriteLine($"Task 2 працює на потоці ID: {Environment.CurrentManagedThreadId}");
            return SumSegment(array, third, third * 2);
        });

        Task<double> task3 = Task.Run(() => 
        {
            Console.WriteLine($"Task 3 працює на потоці ID: {Environment.CurrentManagedThreadId}");
            return SumSegment(array, third * 2, size);
        });

        // Очікуємо завершення всіх завдань
        Task.WaitAll(task1, task2, task3);
        
        // Отримання результатів через .Result та підрахунок загальної суми
        double totalTplSum = task1.Result + task2.Result + task3.Result;
        
        swTpl.Stop();
        Console.WriteLine($"Сума TPL (Task): {totalTplSum:F2}");
        Console.WriteLine($"Час TPL (Task): {swTpl.ElapsedMilliseconds} мс");

   
        // ТЕСТ 3: Паралельне виконання за допомогою ThreadPool
     
        Console.WriteLine("\n[3] Запуск паралельного обчислення через ThreadPool...");
        Stopwatch swThreadPool = Stopwatch.StartNew();

        double[] threadResults = new double[3];
        ManualResetEvent[] resetEvents = new ManualResetEvent[3]
        {
            new ManualResetEvent(false),
            new ManualResetEvent(false),
            new ManualResetEvent(false)
        };

        // Черга задач для ThreadPool
        ThreadPool.QueueUserWorkItem(state => 
        {
            Console.WriteLine($"ThreadPool задача 1 на потоці ID: {Environment.CurrentManagedThreadId}");
            threadResults[0] = SumSegment(array, 0, third);
            resetEvents[0].Set();
        });

        ThreadPool.QueueUserWorkItem(state => 
        {
            Console.WriteLine($"ThreadPool задача 2 на потоці ID: {Environment.CurrentManagedThreadId}");
            threadResults[1] = SumSegment(array, third, third * 2);
            resetEvents[1].Set();
        });

        ThreadPool.QueueUserWorkItem(state => 
        {
            Console.WriteLine($"ThreadPool задача 3 на потоці ID: {Environment.CurrentManagedThreadId}");
            threadResults[2] = SumSegment(array, third * 2, size);
            resetEvents[2].Set();
        });

        // Синхронізація: чекаємо сигналів від усіх трьох подій
        WaitHandle.WaitAll(resetEvents);
        double totalThreadPoolSum = threadResults.Sum();

        swThreadPool.Stop();
        Console.WriteLine($"Сума ThreadPool: {totalThreadPoolSum:F2}");
        Console.WriteLine($"Час ThreadPool: {swThreadPool.ElapsedMilliseconds} мс");
        
        Console.WriteLine("\nТестування завершено успішно!");
    }

    // Метод для обчислення суми елементів у вказаному сегменті масиву
    private static double SumSegment(double[] arr, int start, int end)
    {
        double sum = 0;
        for (int i = start; i < end; i++)
        {
            sum += arr[i];
        }
        return sum;
    }
}