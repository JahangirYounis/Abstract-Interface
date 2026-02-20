using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Interface
{
     class Circle : Shape
    {
        public double radius { get; set; } 
        public Circle(double Radius) 
        {
            radius = Radius;
        }
        public override double Area()
        {
            return Math.PI * radius * radius;
        }
    }
}
