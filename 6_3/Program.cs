using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите строку");
            string  str = Console.ReadLine();
            int lev = 0;
            string str2 = "";
            foreach (char c in str)
            {
                if (c == '{')
                {
                    lev++;
                }
                else
                    if (c == '}')
                {
                    if (lev > 0)
                    {
                        lev--;
                    }
                }
                else
                {
                    if (lev == 0)
                        str2 += c;
                }
                


            }
            Console.WriteLine(str2);
            Console.ReadKey();

        }
    }
}
