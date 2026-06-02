using System;
using System.Diagnostics;
using System.Threading.Tasks;

static class Program
{
    // Розмір великого масиву для основних тестів (можна зменшити до 30_000_000, якщо не вистачає ОЗУ)
    const int N = 30_000_000; 
    const int M = (int)(0.0002 * N); // Розмір для тестів із вкладеним навантаженням

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        double[] a, b;

        if (args.Length == 0)
        {
            Console.WriteLine("Будь ласка, запустіть програму з одним із тест-аргументів:");
            Console.WriteLine("  dotnet run -- test=seq");
            Console.WriteLine("  dotnet run -- test=par");
            Console.WriteLine("  dotnet run -- test=par2");
            Console.WriteLine("  dotnet run -- test=par4");
            Console.WriteLine("  dotnet run -- test=par8");
            Console.WriteLine("  dotnet run -- test=par-1");
            Console.WriteLine("  dotnet run -- test=loadTrue");
            Console.WriteLine("  dotnet run -- test=loadFalse");
            return;
        }

        string mode = args[0];

        switch (mode)
        {
            case "test=seq":
                a = InitializeArray(N);
                RunSequential(a);
                break;
            case "test=par":
                a = InitializeArray(N);
                RunParallelFor(a);
                break;
            case "test=par2":
                a = InitializeArray(N);
                RunParallelForWithOption(a, 2);
                break;
            case "test=par4":
                a = InitializeArray(N);
                RunParallelForWithOption(a, 4);
                break;
            case "test=par8":
                a = InitializeArray(N);
                RunParallelForWithOption(a, 8);
                break;
            case "test=par-1":
                a = InitializeArray(N);
                RunParallelForWithOption(a, -1);
                break;
            case "test=loadTrue":
                b = InitializeArray(M);
                RunParallelForWithOptionWithLoad(b, -1, true);
                break;
            case "test=loadFalse":
                b = InitializeArray(M);
                RunParallelForWithOptionWithLoad(b, -1, false);
                break;
            default:
                Console.WriteLine($"Невідомий аргумент тесту: {mode}");
                break;
        }
    }

    // 1. Послідовна обробка
    static void RunSequential(double[] a)
    {
        Console.WriteLine($"[Тест] Послідовний цикл для N = {a.Length}");
        Stopwatch sw = Stopwatch.StartNew();
        for (int i = 0; i < a.Length; i++)
        {
            a[i] = CalcResultItem(a, i);
        }
        sw.Stop();
        Console.WriteLine($"Послідовний час: {sw.ElapsedMilliseconds} мс");
    }

    // 2. Стандартний Parallel.For
    static void RunParallelFor(double[] a)
    {
        Console.WriteLine($"[Тест] Parallel.For (дефолтний) для N = {a.Length}");
        Stopwatch sw = Stopwatch.StartNew();
        Parallel.For(0, a.Length, i =>
        {
            a[i] = CalcResultItem(a, i);
        });
        sw.Stop();
        Console.WriteLine($"Паралельний час (Default): {sw.ElapsedMilliseconds} мс");
    }

    // 3. Parallel.For із фіксованим ступенем паралельності (MaxDegreeOfParallelism)
    static void RunParallelForWithOption(double[] a, int maxDegree)
    {
        Console.WriteLine($"[Тест] Parallel.For з MaxDegreeOfParallelism = {maxDegree} для N = {a.Length}");
        var options = new ParallelOptions { MaxDegreeOfParallelism = maxDegree };
        
        Stopwatch sw = Stopwatch.StartNew();
        Parallel.For(0, a.Length, options, i =>
        {
            a[i] = CalcResultItem(a, i);
        });
        sw.Stop();
        Console.WriteLine($"Паралельний час (MaxDegree={maxDegree}): {sw.ElapsedMilliseconds} мс");
    }

    // 4. Тест нерівномірного навантаження
    static void RunParallelForWithOptionWithLoad(double[] a, int maxDegree, bool averageLoad)
    {
        string typeLoad = averageLoad ? "РІВНОМІРНЕ" : "НЕРІВНОМІРНЕ";
        Console.WriteLine($"[Тест] Навантаження: {typeLoad} (Розмір M = {a.Length})");
        
        var options = new ParallelOptions { MaxDegreeOfParallelism = maxDegree };
        int baseLen = (int)(0.5 * a.Length);

        Stopwatch sw = Stopwatch.StartNew();
        Parallel.For(0, a.Length, options, i =>
        {
            // Визначаємо складність ітерації
            int len = averageLoad ? baseLen : i; 
            
            // Імітація важких математичних розрахунків
            double temp = 0;
            for (int j = 0; j < len; j++)
            {
                temp += Math.Sqrt(j) * Math.Sin(j);
            }
            
            a[i] = CalcResultItem(a, i) + temp;
        });
        sw.Stop();
        Console.WriteLine($"Час обробки навантаження ({typeLoad}): {sw.ElapsedMilliseconds} мс");
    }

    private static double[] InitializeArray(int count)
    {
        double[] result = new double[count];
        double rnd = (new Random()).NextDouble();
        for (int i = 0; i < count; i++)
        {
            result[i] = rnd;
        }
        return result;
    }

    private static double CalcResultItem(double[] a, int i)
    {
        return Math.Sqrt(a[i]) + Math.Sin(a[i]);
    }
}