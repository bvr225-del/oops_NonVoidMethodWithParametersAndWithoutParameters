using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops_NonVoidMethodWithParametersAndWithoutParameters
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //mc is the object name.you can give any name here
            my_class mc = new my_class();//object creation 
            Console.WriteLine("enter first number:");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine("enter second number:");
            int y = int.Parse(Console.ReadLine());
            int z = mc.Add(x, y);
            Console.WriteLine("Addition result is:" + z);
            string k = mc.Uppercase();
            Console.WriteLine("uppercase string is:" + k);
            Console.ReadLine();
        }
    }
}
