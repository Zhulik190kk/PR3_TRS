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
        int N = 5;
        Thread[] threads = new Thread[N];

        for (int i = 0; i < N; i++)
        {
            threads[i] = new Thread(Run);
            threads[i].Start();
        }

        foreach (var t in threads)
            t.Join();
    }
}