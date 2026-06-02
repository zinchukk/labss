using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    // Обмеження на 2 паралельні асинхронні задачі
    static readonly SemaphoreSlim semaphoreSlim = new SemaphoreSlim(initialCount: 2);

    static async Task Main()
    {
        Console.WriteLine("=== ЗАПУСК ТЕСТУ: SEMAPHORESLIM (Async/Await) ===\n");
        
        Task[] tasks = new Task[5];
        for (int i = 1; i <= 5; i++)
        {
            int id = i;
            tasks[i - 1] = WorkerAsync(id);
        }

        await Task.WhenAll(tasks);
        Console.WriteLine("\nУсі асинхронні задачі успішно виконано.");
    }

    static async Task WorkerAsync(int id)
    {
        Console.WriteLine($"Задача {id} очікує дозволу асинхронно...");
        await semaphoreSlim.WaitAsync(); // Потік не блокується ОС, а звільняється для інших задач

        try
        {
            Console.WriteLine($"  [СТАРТ] Задача {id} почала виконання у критичній секції.");
            await Task.Delay(1500); // Асинхронне очікування
            Console.WriteLine($"  [ФІНІШ] Задача {id} завершилась і звільняє ліміт.");
        }
        finally
        {
            semaphoreSlim.Release();
        }
    }
}