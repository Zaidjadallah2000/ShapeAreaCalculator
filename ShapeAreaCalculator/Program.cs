using System;
namespace ShapeAreaCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
         List<Shape> shapes = new List<Shape>()
         {
             new Rectangle(3,3),
             new Rectangle(2,2),
             new Circle(5.8),
             new Circle(7.4)

         };
            double sumareas = 0;
            foreach (var item in shapes)
            {
                sumareas += item.GetArea();
            }
            Console.WriteLine($"Total Sum Areas = {sumareas.ToString("f2")}");

        }


    }
}