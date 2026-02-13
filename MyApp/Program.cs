using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WSUniversalLib;

namespace MyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, it is a main program\n");
            Calculation class1 = new Calculation();
            Console.WriteLine(class1.GetQuantityForProduct(3,1,15,20,45));
           
        }
    }
}
