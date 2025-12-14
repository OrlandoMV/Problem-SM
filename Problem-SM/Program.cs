using System;
using System.Diagnostics;

namespace SearchMethodsPractice
{
    class SearchDemo
    {
        //Linear Search
        public static int LinearSearch(int[] array, int target)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == target)
                    return i;
            }
            return -1;
        }

        //Binary Search
        public static int BinarySearch(int[] array, int target)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left <= right)
            {
                int middle = (left + right) / 2;

                if (array[middle] == target)
                    return middle;
                else if (array[middle] < target)
                    left = middle + 1;
                else
                    right = middle - 1;
            }
            return -1;
        }

        static void Main(string[] args)
        {
            const int SIZE = 100000;
            int[] grades = new int[SIZE];
            Random rand = new Random();

            for (int i = 0; i < SIZE; i++)
                grades[i] = rand.Next(0, 101);

            int targetGrade = grades[rand.Next(SIZE)];

            Stopwatch timer = new Stopwatch();

            // Linear Search
            timer.Start();
            int linearResult = LinearSearch(grades, targetGrade);
            timer.Stop();
            Console.WriteLine("Linear Search:");
            Console.WriteLine($"Found at position: {linearResult}");
            Console.WriteLine($"Time: {timer.ElapsedMilliseconds} ms\n");

            // Sort array
            Array.Sort(grades);

            // Binary Search
            timer.Restart();
            int binaryResult = BinarySearch(grades, targetGrade);
            timer.Stop();
            Console.WriteLine("Binary Search:");
            Console.WriteLine($"Found at position: {binaryResult}");
            Console.WriteLine($"Time: {timer.ElapsedMilliseconds} ms");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
