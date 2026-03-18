using System;
using System.Windows.Forms;

namespace Zadanie5
{
    public class Triangle
    {
        public double a;
        public double b;
        public double c;

        public Triangle(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public bool IsValid()
        {
            return (a + b > c) && (a + c > b) && (b + c > a);
        }

        public string PrintSides()
        {
            return $"Стороны: a={a}, b={b}, c={c}";
        }

        public static void CreateTriangles(Label label)
        {
            Triangle triangle1 = new Triangle(3, 4, 5);
            Triangle triangle2 = new Triangle(1, 2, 4);

            label.Text += "Треугольник 1\n";
            label.Text += triangle1.PrintSides() + "\n";
            label.Text += $"Может существовать: {triangle1.IsValid()}\n";

            label.Text += "Треугольник 2\n";
            label.Text += triangle2.PrintSides() + "\n";
            label.Text += $"Может существовать: {triangle2.IsValid()}\n";
        }
    }
}