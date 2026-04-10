using System;
using System.Threading;

class Program
{
    static AutoResetEvent ev = new AutoResetEvent(false);

    static void Run()
    {
        for (int i = 0; i <= 10; i++)
        {
            Console.Write(i + " ");

            if (i == 4)
            {
                Console.WriteLine("\n[Потік зупинився...]");

                ev.Set();   
                Thread.Sleep(100);

                ev.WaitOne();  

                Console.WriteLine("[Потік продовжив]");
            }

            Thread.Sleep(100);
        }
    }

    static void Main()
    {
        Thread t = new Thread(Run);
        t.Start();

        ev.WaitOne();

        Console.WriteLine("\n[Головний потік: пауза]");
        Thread.Sleep(2000);

        Console.WriteLine("[Головний потік: продовжує]");
        ev.Set();
        t.Join();
    }
}