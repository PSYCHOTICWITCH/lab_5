using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_5
{
    internal class MenuClass
    {
        public static void PrintList(string title, List<string> items)
        {
            Console.WriteLine($"\n{title}:");
            if (items.Count == 0)
            {
                Console.WriteLine("Нет данных.");
                return;
            }

            foreach (string item in items)
                Console.WriteLine("  " + item);
        }
    }
}
