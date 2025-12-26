 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace function_pow
{
    class Program
    {
        public static int pow(int a, int b)
        {
            if (b == 0)
                return 1;
            return a * pow(a, b - 1);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("enter number1:");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("enter number2:");
            int b = int.Parse(Console.ReadLine());
            
            Console.WriteLine("result:"+pow(a,b));

            Console.ReadKey();

        }
    }
}
