using System;
using System.Threading;
using System.Windows;

namespace Zavd4  
{
    public partial class MainWindow : Window
    {
        private struct TimeData
        {
            public int Hours;
            public int Minutes;
            public int Seconds;
        }

        private static TimeData globalTime;
        private static readonly Mutex mtx = new Mutex();

        private readonly CancellationTokenSource cts = new CancellationTokenSource();

        private Thread readerThread;
        private Thread displayThread;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            readerThread = new Thread(() => TimeReader(cts.Token))
            {
                IsBackground = true,
                Name = "TimeReader"
            };

            displayThread = new Thread(() => TimeDisplayer(cts.Token))
            {
                IsBackground = true,
                Name = "TimeDisplayer"
            };

            readerThread.Start();
            displayThread.Start();
        }

        private void TimeReader(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                DateTime now = DateTime.Now;

                mtx.WaitOne();
                try
                {
                    globalTime.Hours = now.Hour;
                    globalTime.Minutes = now.Minute;
                    globalTime.Seconds = now.Second;
                }
                finally
                {
                    mtx.ReleaseMutex();
                }

                Thread.Sleep(1000);
            }
        }

        private void TimeDisplayer(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                string timeString;

                mtx.WaitOne();
                try
                {
                    timeString = $"{globalTime.Hours:D2}:{globalTime.Minutes:D2}:{globalTime.Seconds:D2}";
                }
                finally
                {
                    mtx.ReleaseMutex();
                }

                Dispatcher.Invoke(() => txtTime.Text = timeString);

                Thread.Sleep(200);
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            cts.Cancel();

            readerThread?.Join(500);
            displayThread?.Join(500);

            cts.Dispose();
        }
    }
}