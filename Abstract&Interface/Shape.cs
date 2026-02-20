using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstract_Interface
{
    abstract class Shape
    {
        public abstract double Area();
        public void Display()
        {
            Console.WriteLine("Displaying Shape info");
        }
    }
}
