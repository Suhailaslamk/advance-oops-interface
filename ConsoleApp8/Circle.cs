using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp8
{
    interface IShape
    {
       double getArea();
    }
     class Circle : IShape
    {
        double Radius;

        public Circle(double radius)
        {
            Radius = radius;
        }




        public double getArea()
        {
           return  Math.PI * Radius * Radius;
            
        }
       
    }
}
