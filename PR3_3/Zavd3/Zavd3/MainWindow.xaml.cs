using System;
using System.Threading;
using System.Windows;

namespace Zavd3
{
    public partial class MainWindow : Window
    {
        object lockObj = new object();

        public MainWindow()
        {
            InitializeComponent();
        }

        void WorkNoSync(object name)
        {
            for (int i = 0; i < 10; i++)
            {
                Dispatcher.Invoke(() =>
                {
                    listBox1.Items.Add($"{name}: {i}");
                    listBox1.ScrollIntoView(listBox1.Items[listBox1.Items.Count - 1]);
                });

                Thread.Sleep(100);
            }
        }

        void WorkLock(object name)
        {
            lock (lockObj)
            {
                for (int i = 0; i < 10; i++)
                {
                    Dispatcher.Invoke(() =>
                    {
                        listBox1.Items.Add($"{name}: {i}");
                        listBox1.ScrollIntoView(listBox1.Items[listBox1.Items.Count - 1]);
                    });

                    Thread.Sleep(100);
                }
            }
        }

        private void btn2Threads_Click(object sender, RoutedEventArgs e)
        {
            new Thread(() => WorkNoSync("T1")).Start();
            new Thread(() => WorkNoSync("T2")).Start();
        }

        private void btn3Threads_Click(object sender, RoutedEventArgs e)
        {
            new Thread(() => WorkNoSync("T1")).Start();
            new Thread(() => WorkNoSync("T2")).Start();
            new Thread(() => WorkNoSync("T3")).Start();
        }

        private void btnNThreads_Click(object sender, RoutedEventArgs e)
        {
            int N = 5;

            for (int i = 0; i < N; i++)
            {
                int index = i;
                new Thread(() => WorkNoSync($"T{index}")).Start();
            }
        }

        private void btnLock_Click(object sender, RoutedEventArgs e)
        {
            new Thread(() => WorkLock("T1")).Start();
            new Thread(() => WorkLock("T2")).Start();
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            listBox1.Items.Clear();
        }
        private void ListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
        }
    }
}