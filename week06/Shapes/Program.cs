using System;

class Program
{
    static void Main(string[] args)
    {
        //List to hold shapes
        List<Shape> shapes = new List<Shape>();

        //Objects of each shapes

        Square square = new Square("Yellow", 5);
        shapes.Add(square);

        Rectangle rectangle = new Rectangle("Red", 3.4, 4.2);
        shapes.Add(rectangle);

        Circle circle = new Circle("Blue", 6);
        shapes.Add(circle);
        
        //Iterate through each shapes
        foreach (Shape s in shapes)
        {
            string color = s.GetColor();
            double area = s.GetArea();

            Console.WriteLine($"The {color} shape has an area of {area}.");
        }

    }

}