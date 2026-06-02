using System;
using System.Collections.Generic;
using System.Threading;

class Program
{
    // Глобальні змінні для Кроку 1 (Barrier)
    static Barrier barrier = null!;
    static readonly Mutex fileMutex = new();
    static readonly List<string> results = new();
    static readonly Random rnd = new();

    static readonly string[] phaseNames = {
        "Перевірка доступності баз даних",
        "Виконання запитів",
        "Обробка і збереження результатів"
    };

    static void Main()
    {

            RunBarrier();           // Крок 1: Координація фаз через Barrier
       // CountdownExample();     // Крок 2: Координація завершення потоків
      // ManualResetExample();   // Крок 3: Координація старту через ManualResetEvent
     // AutoResetExample();     // Крок 4: Послідовний "турнікет" через AutoResetEvent
    }

    // КРОК 1. КООРДИНАЦІЯ ФАЗ ЗА ДОПОМОГОЮ BARRIER

    private static void RunBarrier()
    {
        Console.WriteLine("ЗАПУСК ТЕСТУ: BARRIER\n");
        results.Clear();

        // Створюємо бар'єр на 3 учасники (3 потоки баз даних)
        barrier = new Barrier(participantCount: 3, (b) =>
        {
            // Цей callback викликається автоматично, коли ВСІ потоки дійшли до межі фази
            if (b.CurrentPhaseNumber < phaseNames.Length)
            {
                Console.WriteLine($"\n[БАР'ЄР] Фаза '{phaseNames[b.CurrentPhaseNumber]}' ПОВНІСТЮ ЗАВЕРШЕНА для всіх потоків.\n");
            }
        });

        // Створюємо та запускаємо 3 робочі потоки
        Thread[] threads = new Thread[3];
        for (int i = 0; i < 3; i++)
        {
            int id = i + 1;
            threads[i] = new Thread(() => DatabaseTask(id));
            threads[i].Start();
        }

        // Чекаємо завершення всіх потоків
        foreach (var t in threads) t.Join();

        // Виводимо фінальні результати з нашого "файлу"
        Console.WriteLine("\n ПІДСУМКОВИЙ ЗВІТ З ФАЙЛУ (results)");
        foreach (var res in results)
        {
            Console.WriteLine(res);
        }
    }

    static void DatabaseTask(int id)
    {
        // Фаза 1: Перевірка доступності
        Console.WriteLine($"База {id}: Початок перевірки доступності...");
        Thread.Sleep(rnd.Next(500, 1200));
        Console.WriteLine($"База {id}: Перевірку доступності закінчено. Чекаю інших...");
        barrier.SignalAndWait(); // Чекаємо, поки всі 3 бази закінчать Фазу 1

        // Фаза 2: Виконання запитів
        Console.WriteLine($"База {id}: Виконую запит до даних...");
        Thread.Sleep(rnd.Next(800, 1500));
        Console.WriteLine($"База {id}: Запит виконано успішно. Чекаю інших...");
        barrier.SignalAndWait(); // Чекаємо, поки всі 3 бази закінчать Фазу 2

        // Фаза 3: Обробка і збереження результатів 
        Console.WriteLine($"База {id}: Обробка отриманих даних...");
        Thread.Sleep(rnd.Next(100, 300));
        
        // Запис у спільний ресурс (імітація файлу) під захистом Mutex
        fileMutex.WaitOne();
        try
        {
            results.Add($"[Звіт] База {id} успішно зберегла результати обробки о {DateTime.Now.ToLongTimeString()}.");
            Console.WriteLine($"База {id}: Дані записано у спільний файл.");
        }
        finally
        {
            fileMutex.ReleaseMutex();
        }

        barrier.SignalAndWait(); // Фінальна синхронізація завершення роботи
    }

    // КРОК 2. COUNTDOWNEVENT (Координація завершення)

    static void CountdownExample()
    {
        Console.WriteLine("ЗАПУСК ТЕСТУ: COUNTDOWNEVENT\n");
        int workers = 3;
        
        // Ініціалізуємо лічильник значенням 3
        using CountdownEvent countdown = new CountdownEvent(workers);

        for (int i = 1; i <= workers; i++)
        {
            int id = i;
            Thread t = new Thread(() => CountdownWork(id, countdown));
            t.Start();
        }

        Console.WriteLine("Головний потік: Чекаю на завершення усіх робітників через Wait()...");
        countdown.Wait(); // Блокує головний потік, поки лічильник не стане 0

        Console.WriteLine("\nГоловний потік: СИГНАЛ ОТРИМАНО! Всі робітники завершили роботу. Програму закрито.");
    }

    private static void CountdownWork(int id, CountdownEvent countdown)
    {
        Console.WriteLine($"  Робітник {id}: Почав обробку джерела...");
        Thread.Sleep(1000 + id * 400); // Імітація роботи
        Console.WriteLine($"  Робітник {id}: Завершив роботу і сигналізує Signal()!");
        
        countdown.Signal(); // Зменшує лічильник на 1
    }

    // КРОК 3. MANUALRESETEVENT (Загальний старт)

    static void ManualResetExample()
    {
        Console.WriteLine("ЗАПУСК ТЕСТУ: MANUALRESETEVENT\n");
        
        // Створюємо в заблокованому стані (false)
        using ManualResetEvent mre = new ManualResetEvent(false);

        Thread[] threads = new Thread[2];
        for (int i = 1; i <= 2; i++)
        {
            int id = i;
            threads[i - 1] = new Thread(() =>
            {
                Console.WriteLine($"Потік {id} запустився, але очікує сигналу...");
                mre.WaitOne(); // Блокує потік, поки подія закрита
                Console.WriteLine($"Потік {id} отримав сигнал і почав роботу!");
                Thread.Sleep(500);
                Console.WriteLine($"Потік {id} успішно завершив виконання.");
            });
            threads[i - 1].Start();
        }

        Console.WriteLine("Головний потік: Робимо підготовку системи (~1.5 с)...");
        Thread.Sleep(1500);

        Console.WriteLine("Головний потік: Надсилаю загальний сигнал (Set)...");
        mre.Set(); // Відкриває "ворота" — ВСІ потоки проходять одночасно

        Thread.Sleep(1000);
        Console.WriteLine("Головний потік: Скидаю подію (Reset)...");
        mre.Reset(); // Ворота знову закриті для майбутніх потоків

        foreach (var t in threads) t.Join();
    }


    // КРОК 4. AUTORESETEVENT (Послідовний турнікет)

    static void AutoResetExample()
    {
        Console.WriteLine("ЗАПУСК ТЕСТУ: AUTORESETEVENT\n");
        
        // Створюємо в заблокованому стані (false)
        using AutoResetEvent are = new AutoResetEvent(false);

        for (int i = 1; i <= 3; i++)
        {
            int id = i;
            new Thread(() =>
            {
                Console.WriteLine($"Потік {id} очікує сигнал...");
                are.WaitOne(); // Чекає сигналу. Пройде лише ОДИН потік за один Set()
                Console.WriteLine($"Потік {id} отримав сигнал і продовжив роботу.");
                Thread.Sleep(300);
            }).Start();
        }

        Thread.Sleep(1000); // Даємо потокам запуститись

        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"Основний потік -> Set() №{i}");
            are.Set(); // Пропускає лише одного та автоматично закривається назад
            Thread.Sleep(700); // Пауза перед наступним пропуском
        }
    }
}