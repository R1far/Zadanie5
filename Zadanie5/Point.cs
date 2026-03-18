using System;
using System.Windows.Forms;

namespace Zadanie5
{
    public class Point
    {
        public int X = 0;
        public int Y = 0;

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void Deconstruct(out int x, out int y)
        {
            x = X;
            y = Y;
        }

        public static void CreatePoints(Label label)
        {
            Point point1 = new Point(10, 20);
            (int x, int y) = point1;

            label.Text += $"Координаты первой точки: X={x}, Y={y}\n";

            Point point2 = new Point(5, 7);
            (_, int Y) = point2;

            label.Text += $"Координата Y второй точки: {Y}\n";
        }
    }
}