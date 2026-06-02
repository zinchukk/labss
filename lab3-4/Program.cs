using System.Diagnostics;

class LabWork
{
    // Налаштування навантаження (~0.5-1 сек для 10_000_000, ~5-10 сек для 100_000_000)
    const int ITERATION_COUNT = 10_000_000;

    static object _syncLock = new object();
    static List<string> _executionOrder = new List<string>();

    static Stopwatch StartMeasure()
    {
        _executionOrder.Clear();
        return Stopwatch.StartNew();
    }

   
    static void PerformHeavyTask(object? idAsObject)
    {
        string taskId = (string)(idAsObject ?? "???");
        double value = 6464.3232;

        for (int step = 0; step < ITERATION_COUNT; step++)
        {
            value = Math.Pow(value, 2);
            value += 0.00000000001;
            value = Math.Sqrt(value);
        }

        lock (_syncLock)
        {
            _executionOrder.Add(taskId);
        }
    }

    static void Main()
    {
        int availableCores = Environment.ProcessorCount;

        Console.WriteLine($"Процесор: {availableCores} логічних ядер\n");
        
        Console.WriteLine("РЕЖИМ 1 — ПОСЛІДОВНИЙ ЦИКЛ");
        for (int taskCount = 1; taskCount <= availableCores + 1; taskCount++)
        {
            var stopwatch = StartMeasure();

            for (int index = 0; index < taskCount; index++)
                PerformHeavyTask($"{index:D2}");

            stopwatch.Stop();
            Console.WriteLine($"{taskCount,2}: {stopwatch.ElapsedMilliseconds,5} мс | {string.Join(",", _executionOrder)}");
        }

        Console.WriteLine("\nРЕЖИМ 2 — ЛЯМБДА-ПОТОКИ");
        for (int taskCount = 1; taskCount <= availableCores + 1; taskCount++)
        {
            var stopwatch = StartMeasure();
            var threadArray = new Thread[taskCount];

            for (int pos = 0; pos < taskCount; pos++)
            {
                int capturedIndex = pos;
                threadArray[pos] = new Thread(() => PerformHeavyTask($"{capturedIndex:D2}"));
                threadArray[pos].Start();
            }
            foreach (var worker in threadArray) worker.Join();

            stopwatch.Stop();
            Console.WriteLine($"{taskCount,2}: {stopwatch.ElapsedMilliseconds,5} мс | {string.Join(",", _executionOrder)}");
        }

        Console.WriteLine("\nРЕЖИМ 3 — СТАТИЧНИЙ МЕТОД");
        for (int taskCount = 1; taskCount <= availableCores + 1; taskCount++)
        {
            var stopwatch = StartMeasure();
            var threadArray = new Thread[taskCount];

            for (int pos = 0; pos < taskCount; pos++)
            {
                threadArray[pos] = new Thread(PerformHeavyTask);
                threadArray[pos].Start($"{pos:D2}");
            }
            foreach (var worker in threadArray) worker.Join();

            stopwatch.Stop();
            Console.WriteLine($"{taskCount,2}: {stopwatch.ElapsedMilliseconds,5} мс | {string.Join(",", _executionOrder)}");
        }

        Console.WriteLine("\nРЕЖИМ 4 — ПУЛ ПОТОКІВ (ThreadPool)");
        for (int taskCount = 1; taskCount <= availableCores + 1; taskCount++)
        {
            var stopwatch = StartMeasure();
            var completionEvents = new ManualResetEvent[taskCount];

            for (int pos = 0; pos < taskCount; pos++)
            {
                completionEvents[pos] = new ManualResetEvent(false);
                int capturedPos = pos;
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    PerformHeavyTask($"{capturedPos:D2}");
                    completionEvents[capturedPos].Set();
                });
            }

            WaitHandle.WaitAll(completionEvents);
            stopwatch.Stop();
            Console.WriteLine($"{taskCount,2}: {stopwatch.ElapsedMilliseconds,5} мс | {string.Join(",", _executionOrder)}");
        }

        Console.WriteLine("\nРЕЖИМ 5 — ПРІОРИТЕТИ ПОТОКІВ");
        ThreadPriority[] priorityLevels = {
            ThreadPriority.Lowest,
            ThreadPriority.BelowNormal,
            ThreadPriority.Normal,
            ThreadPriority.AboveNormal,
            ThreadPriority.Highest
        };

        foreach (int taskCount in new[] { availableCores / 2, availableCores, availableCores + 2 })
        {
            var stopwatch = StartMeasure();
            var threadArray = new Thread[taskCount];

            for (int pos = 0; pos < taskCount; pos++)
            {
                threadArray[pos] = new Thread(PerformHeavyTask);
                threadArray[pos].Priority = priorityLevels[pos % priorityLevels.Length];
            }
            for (int pos = 0; pos < taskCount; pos++)
                threadArray[pos].Start($"{pos:D2}");

            foreach (var worker in threadArray) worker.Join();

            stopwatch.Stop();
            Console.WriteLine($"{taskCount,2}: {stopwatch.ElapsedMilliseconds,5} мс | {string.Join(",", _executionOrder)}");
        }
    }
}