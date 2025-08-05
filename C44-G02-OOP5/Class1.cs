using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calsses
{
    internal class Point3D : ICloneable
    {
        public double x_axis;
        public double y_axis;
        public double z_axis;

     public  Point3D(double x,  double y)
        {
            x_axis = x;
            y_axis = y;

        }

       public Point3D(double x,double y,double z): this(x,y)
        {
            z_axis = z; 
        }

        public override string ToString()
        {
            return $"Point Coordinates: ({x_axis},{y_axis},{z_axis})";
        }


        public static void Swap(Point3D point1 , Point3D point2)
        {
            Point3D temp = new Point3D(point1.x_axis,point1.y_axis);
            

            point1.x_axis = point2.x_axis;
            point1.y_axis = point2.y_axis;

            point2.x_axis = temp.x_axis;
            point2.y_axis = temp.y_axis;


        }




        public object Clone()
        {
            return new Point3D(x_axis, y_axis, z_axis);
        }



        
      

    }
}
