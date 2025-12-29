using System;

class Program
{
    static void Main()
    {
        int[] arr = GetArray();

        Console.WriteLine("\nВихiдний масив:");
        PrintArray(arr);

        ProcessArray(arr);

        Console.WriteLine("\nМасив пiсля обробки:");
        PrintArray(arr);
    }

    static int[] GetArray()
    {
        Console.WriteLine("Оберiть спосiб заповнення масиву:");
        Console.WriteLine("1 - Випадкове заповнення");
        Console.WriteLine("2 - Введення кожного елемента в окремому рядку");
        Console.WriteLine("3 - Введення всiх елементiв в одному рядку через пробiл");
        Console.Write("Ваш вибiр: ");

        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Console.Write("Введiть кiлькiсть елементiв: ");
                int m = int.Parse(Console.ReadLine());
                int[] arr1 = new int[m];
                Random rnd = new Random();
                for (int i = 0; i < m; i++)
                {
                    arr1[i] = rnd.Next(-10, 11);
                }
                return arr1;

            case 2:
                Console.Write("Введiть кiлькiсть елементiв: ");
                int n = int.Parse(Console.ReadLine());
                int[] arr2 = new int[n];
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"Елемент {i + 1}: ");
                    arr2[i] = int.Parse(Console.ReadLine());
                }
                return arr2;

            case 3:
                Console.Write("Введiть елементи масиву через пробiл: ");
                string[] parts = Console.ReadLine().Split(new char[] { ' ', '\t' },
                    StringSplitOptions.RemoveEmptyEntries);
                int[] arr3 = new int[parts.Length];
                for (int i = 0; i < parts.Length; i++)
                {
                    arr3[i] = int.Parse(parts[i]);
                }
                return arr3;

            default:
                Console.WriteLine("Невiрний вибiр. Використовується випадкове заповнення.");
                Console.Write("Введiть кiлькiсть елементiв: ");
                int def = int.Parse(Console.ReadLine());
                int[] arrDef = new int[def];
                Random rndDef = new Random();
                for (int i = 0; i < def; i++)
                {
                    arrDef[i] = rndDef.Next(-10, 11);
                }
                return arrDef;
        }
    }

    static void PrintArray(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
    }

    static void ProcessArray(int[] arr)
    {
        int firstNegativeIndex = 0;
        while (firstNegativeIndex < arr.Length && arr[firstNegativeIndex] >= 0)
        {
            firstNegativeIndex++;
        }

        if (firstNegativeIndex == arr.Length)
        {
            Console.WriteLine("\nУ масивi немає вiд'ємних елементiв. Замiна не виконується.");
            return;
        }

        for (int j = 0; j < firstNegativeIndex; j++)
        {
            arr[j] = 2;
        }

        Console.WriteLine($"\nЗамiнено {firstNegativeIndex} елементiв перед першим вiд'ємним числом (iндекс {firstNegativeIndex}).");
    }
}
