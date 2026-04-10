using System;
using System.Diagnostics;
using System.Threading;

class Program
{
    static void Main()
    {
        Process.Start("dotnet", "/Users/danilamakovskiy/VSC/PR3/3.2-1.1/bin/Debug/net10.0/Example_3_2_1_Starter.dll");

        for (int j = 0; j < 10; j++)
        {
            for (int i = 0; i < 10; i++)
            {
                Console.Write(j + " ");
                Thread.Sleep(100);
            }
            Console.WriteLine();
        }
    }
}