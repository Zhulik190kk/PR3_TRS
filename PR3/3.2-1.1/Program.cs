using System;
using System.Diagnostics;
using System.Threading;

namespace Example_3_2_1_Starter
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Батьківський процес.");

            string mtxName = "MyMutex";
            Mutex mutex = new Mutex(false, mtxName);
            
            string dllPath = "/Users/danilamakovskiy/VSC/PR3/3.2-1/bin/Debug/net10.0/Example_3_2_1.dll";

            Process proc = new Process();
            proc.StartInfo.FileName = "dotnet";
            proc.StartInfo.Arguments = $"{dllPath} {mtxName}";

            proc.Start();

            for (int j = 0; j < 10; j++)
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