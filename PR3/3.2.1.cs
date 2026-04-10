using System;
using System.Diagnostics;
using System.Threading;

namespace _3._2._1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Батьківський процес.");

            Process newProc = new Process();

            newProc.StartInfo.FileName = "dotnet";
            newProc.StartInfo.Arguments = "\"/Users/danilamakovskiy/Library/Application Support/dotnet/runfile/3.2-90e178ffec1a314088bbe189a4cf2d5b33464eb9d882b2b0e0e3b2fd3cdcca40/bin/debug/3.2.dll\"";

            newProc.Start();

            for (int j = 0; j < 10; j++)
            {
                for (int i = 0; i < 10; i++)
                {
                    Console.Write(j + " ");
                    Thread.Sleep(100);
                }
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}