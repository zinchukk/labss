using System;
using System.Diagnostics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;
using System.Threading.Tasks;

class Program
{
    const int N = 4; // 4 канали (RGBA)
    private const int COLUMNS = 4096;
    private const int ROWS = 4096;

    private static readonly Random RANDOM = new();
    private static float[] image = null!;
    private static float[] filter = null!;
    private static float[] result = null!;

    static void Main()
    {
        Console.WriteLine("Генерація тестових масивів даних (67 млн елементів)...");
        image = Generate();
        filter = Generate();
        result = new float[image.Length];
        Console.WriteLine("Масиви готові до фільтрації.\n");

        // Тест 1. Скалярне послідовне виконання
        ResetResult();
        ApplyFilterScalar();

        // Тест 2. Паралельне виконання (Thread-level)
        ResetResult();
        ApplyFilterParallel();

        // Тест 3. SIMD векторизація (Data-level)
        ResetResult();
        ApplyFilterSimd();
    }

    // 1. ПОСЛІДОВНА ОБРОБКА (SCALAR)
    private static void ApplyFilterScalar()
    {
        Stopwatch sw = Stopwatch.StartNew();
        
        for (int i = 0; i < image.Length; i++)
        {
            result[i] = image[i] + filter[i];
        }
        
        sw.Stop();
        Console.WriteLine($"Scalar Time: {sw.ElapsedMilliseconds} ms");
    }

    // 2. ПАРАЛЕЛЬНА ОБРОБКА ЧЕРЕЗ PARALLEL.FOR
    private static void ApplyFilterParallel()
    {
        Stopwatch sw = Stopwatch.StartNew();
        
        Parallel.For(0, ROWS, y =>
        {
            int rowOffset = y * COLUMNS * N;
            int rowEnd = rowOffset + (COLUMNS * N);
            
            for (int i = rowOffset; i < rowEnd; i++)
            {
                result[i] = image[i] + filter[i];
            }
        });
        
        sw.Stop();
        Console.WriteLine($"Parallel.For Time: {sw.ElapsedMilliseconds} ms");
    }

    // 3. УНІВЕРСАЛЬНИЙ МЕТОД SIMD
    private static void ApplyFilterSimd()
    {
        if (Sse.IsSupported)
        {
            Console.WriteLine("[ОС зафіксувала архітектуру x86/x64]");
            ApplySimdSse();
        }
        else if (AdvSimd.IsSupported)
        {
            Console.WriteLine("[ОС зафіксувала архітектуру ARM / Apple Silicon]");
            ApplySimdNeon();
        }
        else
        {
            Console.WriteLine("[SIMD не підтримується, відкат до Parallel]");
            ApplyFilterParallel();
        }
    }

    // 3.1 SIMD ДЛЯ INTEL / AMD (SSE)
    private static unsafe void ApplySimdSse()
    {
        Stopwatch sw = Stopwatch.StartNew();
        int length = image.Length;

        fixed (float* imageAddr = image, filterAddr = filter, resultAddr = result)
        {
            for (int i = 0; i < length; i += 4)
            {
                Vector128<float> imgVec = Sse.LoadVector128(imageAddr + i);
                Vector128<float> fltVec = Sse.LoadVector128(filterAddr + i);
                
                Vector128<float> resVec = Sse.Add(imgVec, fltVec);
                
                Sse.Store(resultAddr + i, resVec);
            }
        }
        
        sw.Stop();
        Console.WriteLine($"Sse SIMD Time: {sw.ElapsedMilliseconds} ms");
    }

    // 3.2 SIMD ДЛЯ APPLE SILICON / ARM (NEON)
    private static unsafe void ApplySimdNeon()
    {
        Stopwatch sw = Stopwatch.StartNew();
        int length = image.Length;

        fixed (float* imageAddr = image, filterAddr = filter, resultAddr = result)
        {
            for (int i = 0; i < length; i += 4)
            {
                Vector128<float> imgVec = AdvSimd.LoadVector128(imageAddr + i);
                Vector128<float> fltVec = AdvSimd.LoadVector128(filterAddr + i);
                
                Vector128<float> resVec = AdvSimd.Add(imgVec, fltVec);
                
                AdvSimd.Store(resultAddr + i, resVec);
            }
        }
        
        sw.Stop();
        Console.WriteLine($"AdvSimd (Neon) Time: {sw.ElapsedMilliseconds} ms");
    }

    // Допоміжні методи
    private static void ResetResult() => Array.Clear(result, 0, result.Length);

    private static float[] Generate()
    {
        float[] floats = new float[ROWS * COLUMNS * N];
        for (int i = 0; i < ROWS; i++)
        {
            int rowOffset = i * COLUMNS * N;
            for (int j = 0; j < COLUMNS; j++)
            {
                int pixelOffset = rowOffset + (j * N);
                for (int k = 0; k < N; k++)
                {
                    floats[pixelOffset + k] = RANDOM.NextSingle();
                }
            }
        }
        return floats;
    }
}