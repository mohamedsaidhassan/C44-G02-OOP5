using calsses;
using Math;

namespace C44_G02_OOP5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /*

            Point3D p = new Point3D(10,10,10);
            Console.WriteLine(p.ToString());
         
            
            
            //  Read from the User the Coordinates for 2 points P1, P2(Check the input using try Pares, Parse, Convert).
            Console.WriteLine("enter x:");
            double.TryParse(Console.ReadLine(), out double x) ;
            Console.WriteLine("enter y:");
            double.TryParse(Console.ReadLine(), out double y);
            Console.WriteLine("enter z:");
            double.TryParse(Console.ReadLine(), out double z);



            Point3D p1 = new Point3D(x,y,z);
            Console.WriteLine(p1.ToString());

            Console.WriteLine("enter the coordintaes of P2 x then y then z");
            Point3D p2 = new Point3D(Convert.ToDouble(Console.ReadLine()),
                Convert.ToDouble(Console.ReadLine()), 
                Convert.ToDouble(Console.ReadLine()));

            Console.WriteLine(p2.ToString());

            // Q4  4.	Try to use ==
           // If(P1 == P2)   Does it work properly? 


            if (p1 == p2)
            {
                Console.WriteLine("yes");
                Console.WriteLine(p1.GetHashCode());
                Console.WriteLine(p2.GetHashCode());
            }
            else
            {
                Console.WriteLine("No");
                Console.WriteLine(p1.GetHashCode());
                Console.WriteLine(p2.GetHashCode());
            }
            */



            // Q5  5.	Define an array of points and sort this array based on X & Y coordinates

            Point3D[] points = new Point3D[3];

            points[0] = new Point3D(23, 19);
            points[1] = new Point3D(11, 18);
            points[2] = new Point3D(3, 8);

            for (int i =0 ; i<points.Length ; i++) 
            {
                for(int j=0;  j<points.Length-1 ; j++) 
                {
                    double x1 = points[j].x_axis;
                    double y1 = points[j].y_axis;
                    int p = j + 1;
                    double x2 = points[p].x_axis;
                    double y2 = points[p].y_axis;

                    double dot1 = Math.Sqrt(x1 * x1 + y1 * y1);
                    double dot2 = Math.Sqrt(x2 *x2 + y2*y2);

                    if(dot1 > dot2)
                    {
                        Point3D.Swap(points[j], points[j + 1]);
                    }
                   


                }
            }


            for (int i =0; i<points.Length ; i++) 
            {

                Console.WriteLine(points[i].ToString());
            }


            int x = 200;
            int y = 10;


            Console.WriteLine("Add: " + Math.Add(x, y));
            Console.WriteLine("Subtract: " + Math.Substract(x, y));
            Console.WriteLine("Multiply: " + Math.Multiply(x, y));
            Console.WriteLine("Divide: " , Math.Divide(x, y));


        }
    }
}
