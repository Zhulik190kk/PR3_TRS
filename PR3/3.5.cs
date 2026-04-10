using System;
using System.Threading;

namespace _3._5
{
    class Program
    {
        static int[] arr = new int[10];
        static void Run()
        {
            for (int i = 0; i < 10; i++)
            {
                arr[i] = i + 1;
                Thread.Sleep(70);
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("An initial state of the array: ");

            for (int i = 0; i < 10; i++)
            Console.Write(arr[i] + " ");
            Console.WriteLine();

            Thread newThrd = new Thread(Run);
            newThrd.Start();

            Console.Write("A modified state of the array: ");
            for (int i = 0; i < 10; i++)
            {
                Console.Write(arr[i] + " ");
                Thread.Sleep(70);
            }
            Console.WriteLine();
            newThrd.Join();
            Console.ReadKey();
        }
    }
}