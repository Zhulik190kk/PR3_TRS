using System;
using System.Diagnostics;
using System.Threading;

namespace _3._2
{
    class Program
    {
        static AutoResetEvent newEvnt = new AutoResetEvent(false);

        static void Run()
        {
            Console.WriteLine("Дочірній потік з використанням подій з автоматичним скиданням.");

            for (int i = 0; i <= 10; i++)
            {
                Console.Write(i + " ");
                if (i == 4)
                {
                    newEvnt.Set();
                    Thread.Sleep(100);
                    newEvnt.WaitOne();
                    Console.WriteLine();
                }
               
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Головний потік.");
            Thread newThrd = new Thread(Run);
            newThrd.Start();
            newEvnt.WaitOne();

            Console.WriteLine("\nПоловина роботи виконана.");
            Console.WriteLine("Натисніть буль-яку клавішу для продовження...");
            Console.ReadKey();
            newEvnt.Set();
            newThrd.Join();
            Console.ReadKey();
            
        }
    }
}