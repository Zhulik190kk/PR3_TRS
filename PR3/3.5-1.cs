using System;
using System.Threading;

namespace _3._5._1
{
    class Program
    {
        static Semaphore newSem = new Semaphore(0, 1);
        static int[] arr = new int[10];
        static void Run()
        {
            for (int i = 0; i < 10; i++)
            {
                arr[i] = i + 1;
                newSem.Release();
                Thread.Sleep(500);
            }
        }
        static void Main(string[] args)
        {
            Console.Write("An initial state of the array: ");
            for (int i = 0; i < 10; i++)
                Console.Write(arr[i] + " ");
            Console.WriteLine();

            Thread newThrd = new Thread(Run);
            newThrd.Start();

            Console.Write("A modified state of the array: ");
            for (int i = 0; i < 10; i++)
            {
                newSem.WaitOne();
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
            newThrd.Join();
            Console.ReadKey();
        }
    }
}