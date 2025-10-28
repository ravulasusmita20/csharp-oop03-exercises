using System;
class Program
{
    static void Main()
    {
        int[] numbers = GenerateNumbers(10);
        Reverse(numbers);
        PrintNumbers(numbers);
    }
    static int[] GenerateNumbers(int length)
    {
        var a = new int[length];
        for (int i = 0; i < a.Length; i++) a[i] = i + 1;
        return a;
    }
    static void Reverse(int[] a)
    {
        for (int i = 0; i < a.Length / 2; i++)
        {
            int j = a.Length - 1 - i;
            int tmp = a[i]; a[i] = a[j]; a[j] = tmp;
        }
    }
    static void PrintNumbers(int[] a) => Console.WriteLine(string.Join(", ", a));
}
