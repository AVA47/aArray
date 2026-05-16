using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Task1();
        Task2();
        Task3();
        Task4();
        Task5();
        Task6();
        Task7();
        Task8();
        Task9();
        Task10();
        Task11();
    }

    // 1. Является ли массив возрастающей последовательностью
    static void Task1()
    {
        int[] a = { 1, 3, 5, 7 };
        bool inc = true;

        for (int i = 1; i < a.Length; i++)
        {
            if (a[i] <= a[i - 1])
            {
                inc = false;
                break;
            }
        }

        Console.WriteLine(inc ? "Возрастает" : "Не возрастает");
    }

    // 2. Возрастающая подпоследовательность
    static void Task2()
    {
        int[] a = { 1, 2, 1, 2, 3, 4, 0 };
        int maxLen = 1, currLen = 1;

        for (int i = 1; i < a.Length; i++)
        {
            if (a[i] > a[i - 1])
                currLen++;
            else
                currLen = 1;

            if (currLen > maxLen)
                maxLen = currLen;
        }

        Console.WriteLine("Макс длина: " + maxLen);
    }

    // 3. Симметричная подпоследовательность
    static void Task3()
    {
        int[] a = { 1, 2, 3, 2, 1, 4 };
        int maxLen = 1;

        for (int center = 0; center < a.Length; center++)
        {
            int l = center, r = center;
            while (l >= 0 && r < a.Length && a[l] == a[r])
            {
                maxLen = Math.Max(maxLen, r - l + 1);
                l--; r++;
            }

            l = center; r = center + 1;
            while (l >= 0 && r < a.Length && a[l] == a[r])
            {
                maxLen = Math.Max(maxLen, r - l + 1);
                l--; r++;
            }
        }

        Console.WriteLine("Макс длина: " + maxLen);
    }

    // 4. Возрастающая подпоследовательность
    static void Task4()
    {
        int[] a = { 3, 1, 2, 5, 4, 6 };
        int n = a.Length;
        int[] dp = new int[n];

        for (int i = 0; i < n; i++)
        {
            dp[i] = 1;
            for (int j = 0; j < i; j++)
            {
                if (a[j] < a[i])
                    dp[i] = Math.Max(dp[i], dp[j] + 1);
            }
        }

        Console.WriteLine("Макс длина: " + dp.Max());
    }

    // 5. Количество элементов, встречающихся один раз
    static void Task5()
    {
        int[] a = { 1, 2, 2, 3, 4, 4, 5 };
        int count = 0;

        foreach (int x in a)
        {
            if (a.Count(v => v == x) == 1)
                count++;
        }

        Console.WriteLine("Количество: " + count);
    }

    // 6. Элемент, встречающийся максимальное число раз
    static void Task6()
    {
        int[] a = { 1, 2, 2, 3, 3, 3, 4 };

        int result = a
            .GroupBy(x => x)
            .OrderByDescending(g => g.Count())
            .First().Key;

        Console.WriteLine("Элемент: " + result);
    }

    // 7. Количество различных элементов
    static void Task7()
    {
        int[] a = { 1, 2, 2, 3, 3, 4 };
        int count = a.Distinct().Count();

        Console.WriteLine("Различных: " + count);
    }

    // 8. 4 лучших спортсмена
    static void Task8()
    {
        int[] times = { 12, 11, 13, 10, 14, 9 };

        int[] team = times.OrderBy(x => x).Take(4).ToArray();

        Console.WriteLine("Команда:");
        foreach (int t in team)
            Console.WriteLine(t);
    }

    // 9. Сколько элементов первого массива есть во втором
    static void Task9()
    {
        int[] a = { 1, 2, 3, 4 };
        int[] b = { 3, 4, 5, 6 };

        int count = a.Count(x => b.Contains(x));
        Console.WriteLine("Количество: " + count);
    }

    // 10. Является ли массив множеством
    static void Task10()
    {
        int[] a = { 1, 2, 3, 4 };

        bool isSet = a.Length == a.Distinct().Count();
        Console.WriteLine(isSet ? "Множество" : "Не множество");
    }

    // 11. Равны ли два множества
    static void Task11()
    {
        int[] a = { 1, 2, 3 };
        int[] b = { 3, 2, 1 };

        bool equal = a.Distinct().OrderBy(x => x)
                     .SequenceEqual(b.Distinct().OrderBy(x => x));

        Console.WriteLine(equal ? "Множества равны" : "Множества не равны");
    }
}
