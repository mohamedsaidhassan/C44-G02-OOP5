using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_OOP5
{
    public  static  class Math
    {

        public  static object Add(double x, double y) 
        {

            return (x + y);
        }


        public static object Substract(double x, double y)
        {

            return (x - y);
        }
        public static object Divide(double x, double y)
        {
            if (y == 0)
            {
                Console.WriteLine("Error: Cannot divide by zero.");
                return double.NaN; 
            }

            return (x / y);
        }
        public static object Multiply(double x, double y)
        {

            return (x * y);
        }
    }
}
