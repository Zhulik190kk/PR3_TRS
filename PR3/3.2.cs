using System;
using System.Threading;

namespace _3._2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Дочірній процес.");
            for (int j = 10; j <= 20; j++)
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.Write(j + " ");
                    Thread.Sleep(100);
                }
                Console.WriteLine();
            }
            Console.ReadKey();
        }
    }
}