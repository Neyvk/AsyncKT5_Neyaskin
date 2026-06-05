using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

public static class ConsoleExt
{
    public static void WriteLine(string message)
    {
        Console.WriteLine(
            $"[Поток {Environment.CurrentManagedThreadId}] {message}");
    }

    public static async Task WriteLineAsync(string message)
    {
        await Console.Out.WriteLineAsync(
            $"[Поток {Environment.CurrentManagedThreadId}] {message}");
    }
}

class Program
{
    static async IAsyncEnumerable<int> GenerateFibonacciAsync(int count)
    {
        if (count < 0)
            throw new ArgumentException("Количество чисел не может быть отрицательным.");

        int a = 0;
        int b = 1;

        for (int i = 0; i < count; i++)
        {
            await Task.Delay((i + 1) * 500);

            yield return a;

            int next = a + b;
            a = b;
            b = next;
        }
    }

    static async IAsyncEnumerable<int> ReadAndSumLinesAsync(string filePath)
    {

        using StreamReader reader = new StreamReader(filePath);

        string? line;

        while ((line = await reader.ReadLineAsync()) != null)
        {
            int sum = 0;

            try
            {
                sum = line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).Sum();
            }
            catch (FormatException)
            {
                Console.WriteLine($"Ошибка формата данных в строке: {line}");
                continue;
            }

            await Task.Delay(500);
            yield return sum;
        }
    }

    static async Task Main()
    {
        Console.WriteLine("1. Последовательность Фибоначи \n2. Сумма строк в файле");
        int taskNum = int.Parse(Console.ReadLine());
        Console.WriteLine("----------------------------------------------------------");
        switch (taskNum)
        {
            case 1:
                try
                {
                    ConsoleExt.WriteLine("Генерация чисел Фибоначчи:");

                    await foreach (var number in GenerateFibonacciAsync(10))
                    {
                        ConsoleExt.WriteLine(number.ToString());
                    }

                    ConsoleExt.WriteLine("Генерация завершена.");
                }
                catch (Exception ex)
                {
                    ConsoleExt.WriteLine($"Ошибка: {ex.Message}");
                }
                break;
            case 2:
                try
                {
                    await foreach (var sum in ReadAndSumLinesAsync("SumTest.txt"))
                    {
                        ConsoleExt.WriteLine($"Сумма строки: {sum}");
                    }
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine("Файл не найден.");
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Ошибка чтения файла: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Неожиданная ошибка: {ex.Message}");
                }
                break;
            default:
                ConsoleExt.WriteLine("Неверный выбор. Пожалуйста, выберите 1 или 2.");
                break;
        }
        
        
    }
}