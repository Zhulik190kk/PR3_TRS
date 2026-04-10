using System;
using System.Diagnostics;
using System.Threading;

namespace _3._1
{
    class Program
    {
        static object lockOn = new object();
        static void Run()
        {
            Console.WriteLine("Новий потік запущено");
            lock (lockOn)
            {
                Console.WriteLine("Підрахунок: ");
                for (int i = 0; i <= 10; i++)
                {
                    Console.Write(i + " ");
                    Thread.Sleep(200);
                }
                Console.WriteLine();
            }
        }
        static void Main(string[] args)
        {
            Thread newThrd = new Thread(Run);
            Thread newThrd1 = new Thread(Run);

            newThrd.Start();
            newThrd1.Start();

            newThrd.Join();
            newThrd1.Join();

            Console.ReadKey();
            
        }
    }
}
