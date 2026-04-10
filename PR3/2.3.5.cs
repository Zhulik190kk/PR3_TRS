using System;
using System.Threading;

class Program
{
    static Semaphore sem = new Semaphore(0, 1);
    static int[] arr = new int[10];

    static void Run()
    {
        for (int i = 0; i < 10; i++)
        {
            arr[i] = i + 1;
            sem.Release();
            Thread.Sleep(100);
        }
    }

    static void Main()
    {
        Thread t = new Thread(Run);
        t.Start();

        for (int i = 0; i < 10; i++)
        {
            sem.WaitOne();
            Console.Write(arr[i] + " ");
        }

        t.Join();
    }
}