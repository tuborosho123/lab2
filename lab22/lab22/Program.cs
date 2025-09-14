using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int f, n, result;

            Console.WriteLine("введите число 1");

            f = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("введите число 2");

            n = Convert.ToInt32(Console.ReadLine());

            if (f != n & f < n)
            {
                result = n;
              Console.WriteLine(result);
            }
            else if (n < f)
            {
                result = f;
                Console.WriteLine(result);
            }
            else
            {
                result = 0;
                Console.WriteLine(result);
            }




        }
    }
}
