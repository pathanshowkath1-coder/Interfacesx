using System;

namespace Interfacesx
{
    interface Ishape
    {
        void area();
        double perimeter();
    }

    public class Circle : Ishape
    {
        public double radius { get; set; }

        public void area()
        {
            Console.WriteLine("Area of circle is " + (Math.PI * radius * radius));
        }

        public double perimeter()
        {
            return 2 * Math.PI * radius;
        }
    }

    class Rectangle : Ishape
    {
        public double length { get; set; }
        public double width { get; set; }

        public void area()
        {
            Console.WriteLine("Area of rectangle is " + (length * width));
        }

        public double perimeter()
        {
            return 2 * (length + width);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Ishape circle = new Circle() { radius = 5 };

            circle.area();
            Console.WriteLine("Perimeter of circle is " + circle.perimeter());

            Ishape rectangle = new Rectangle() { length = 6, width = 4 };

            rectangle.area();
            Console.WriteLine("Perimeter of rectangle is " + rectangle.perimeter());
        }
    }
}