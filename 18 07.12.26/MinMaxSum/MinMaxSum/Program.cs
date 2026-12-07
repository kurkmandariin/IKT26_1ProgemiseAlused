using System.Numerics;

namespace MinMaxSum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("List number");

            int[] numbers = new int[10] { 1, 10, 15, 7, 22, 3, 35, 78, 34, 99 };

            //sorteerib numbrid alates suuremast väiksemani
            Array.Reverse(numbers);
            foreach (int i in numbers)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("-----------------------------------------------");
            //vastupidine järjestus
            Array.Reverse(numbers);
            foreach (int number in numbers)
            {
                Console.WriteLine(numbers);
            }
        }
    }
}
