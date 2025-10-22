using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatternProgram9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 5;
            for(int i = 1; i <= n; i++)
            {
                for(int j = 1; j <= i; j ++)
                {
                    for(int k = 1; k <= j; k++)
                    {
                        Console.Write("*");
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
            }
        }
    }
}
