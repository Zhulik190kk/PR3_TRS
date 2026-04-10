using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        string path = "/Users/danilamakovskiy/VSC/PR3/3.2-1.1/bin/Debug/net10.0/Example_3_2_1_Starter.dll";
        int N = 5;

        for (int i = 0; i < N; i++)
        {
            Process.Start("dotnet", path + " MyMutex");
        }
    }
}