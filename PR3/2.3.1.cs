using System;
using System.Threading;

class Program
{
    static object lockObj = new object();

    static void Run()
    {
        lock (lockObj)
        {
            for (int i = 0; i < 10; i++)
            {
                Console.Write(i + " ");
                Thread.Sleep(100);
            }
            Console.WriteLine();
        }
    }

    static void Main()
    {
        Thread t1 = new Thread(Run);
        Thread t2 = new Thread(Run);

        t1.Start();
        t2.Start();

        t1.Join();
        t2.Join();
    }
}