using System.Collections;

namespace _20251120_IteratorDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyQueue<int> queue = new MyQueue<int>();

            for (int i = 5; i >= 1; i--)
            {
                queue.Enqueue(i);
            }

            //while (!queue.Empty)
            //{
            //    int item = queue.Dequeue();
            //    Console.WriteLine(item);
            //}

            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();

            IEnumerator enumerator = queue.GetEnumerator();

            while (enumerator.MoveNext())
            {
                Console.WriteLine(enumerator.Current);
            }

            Console.WriteLine();
        }
    }
}
