using System;
using System.Threading;

namespace Example_3_2_1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Дочірній процес.");

            if (args.Length < 1)
            {
                Console.WriteLine("Не передано ім'я Mutex!");
                Thread.Sleep(2000);
                return;
            }

            string mtxName = args[0];
            bool init = false;

            Mutex mutex = new Mutex(init, mtxName);

            for (int j = 10; j <= 20; j++)
            {
                mutex.WaitOne();

                for (int i = 0; i < 10; i++)
                {
                    Console.Write(j + " ");
                    Thread.Sleep(100);
                }

                Console.WriteLine();
                mutex.ReleaseMutex();

                Thread.Sleep(10);
            }

            Thread.Sleep(2000);
        }
    }
}