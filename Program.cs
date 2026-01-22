namespace _20260122_CompositionDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Polyline polyline = new Polyline();

            Point2D p1 = new Point2D(10, 20);
            Point2D p2 = new Point2D(30, 40);
            Point2D p3 = new Point2D(50, 60);
            polyline.Add(p1);
            polyline.Add(p2);
            polyline.Add(p3);

            for (int i = -10; i < polyline.PointsCount; i++)
            {
                //Point2D p = polyline.GetPointByPosition(i);
                //Point2D p = polyline[i];
                //Console.WriteLine($"Point {i}: X={p.X}, Y={p.Y}");

                Console.WriteLine($"Point {i}: X={polyline[i].X}, Y={polyline[i].Y}");
            }
        }
    }
}
