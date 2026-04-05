using System;
using System.Threading;

namespace ConsoleApp2
{
    class Program
    {
        static object locker = new object();
        static int originRow = 0;
        static int originCol = 0;

        static void Main(string[] args)
        {
            Console.CursorVisible = false;

            Console.Write("Введіть кількість прогрес-барів: ");
            int count = int.Parse(Console.ReadLine());

            Thread[] threads = new Thread[count];

            for (int i = 0; i < count; i++)
            {
                threads[i] = new Thread(ProgressBar);
                threads[i].Start(i);
            }

            foreach (var t in threads)
                t.Join();

            Console.SetCursorPosition(0, count + 2);
            
        }

        static void WriteAt(string s, int x, int y)
        {
            lock (locker)
            {
                Console.SetCursorPosition(originCol + x, originRow + y);
                Console.Write(s);
                
            }
        }

   
        static void ProgressBar(object obj)
        {
            int row = (int)obj;
            Random rand = new Random();


            int progress = 0;
            int speed = rand.Next(20, 100);
            

            while (progress <= 100)
            {
                int blocks = progress / 2;
                string bar = "[" + new string('-', blocks) + new string(' ', 50 - blocks) + $"] {progress}%";

                WriteAt(bar, 0, row);

                progress = progress + rand.Next(1, 5);
                Thread.Sleep(speed);
            }

            string finalBar = "[" + new string('$', 50) + "] 100%";
            WriteAt(finalBar, 0, row);
        }
    }
}
