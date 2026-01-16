using System.Windows;
using System.Windows.Media;

namespace WpfPaint.Models
{
    public static class GeometryHelper
    {
        public static PointCollection GetPoints(ShapeType shapeType, double width, double height)
        {
            var points = new PointCollection();

            switch (shapeType)
            {
                case ShapeType.RightTriangle:
                    points.Add(new Point(0, 0));
                    points.Add(new Point(width, height));
                    points.Add(new Point(0, height));
                    break;

                case ShapeType.Triangle:
                    points.Add(new Point(width * 0.5, 0));
                    points.Add(new Point(width, height));
                    points.Add(new Point(0, height));
                    break;

                case ShapeType.Diamond:
                    points.Add(new Point(width * 0.5, 0));
                    points.Add(new Point(width, height * 0.5));
                    points.Add(new Point(width * 0.5, height));
                    points.Add(new Point(0, height * 0.5));
                    break;

                case ShapeType.Pentagon:
                    points.Add(new Point(width * 0.5, 0));
                    points.Add(new Point(width, height * 0.38));
                    points.Add(new Point(width * 0.81, height));
                    points.Add(new Point(width * 0.19, height));
                    points.Add(new Point(0, height * 0.38));
                    break;

                case ShapeType.Hexagon:
                    points.Add(new Point(width * 0.5, 0));
                    points.Add(new Point(width, height * 0.25));
                    points.Add(new Point(width, height * 0.75));
                    points.Add(new Point(width * 0.5, height));
                    points.Add(new Point(0, height * 0.75));
                    points.Add(new Point(0, height * 0.25));
                    break;

                case ShapeType.RightArrow:
                    points.Add(new Point(width * 0.5, 0));
                    points.Add(new Point(width, height * 0.5));
                    points.Add(new Point(width * 0.5, height));
                    points.Add(new Point(width * 0.5, height * 0.75));
                    points.Add(new Point(0, height * 0.75));
                    points.Add(new Point(0, height * 0.25));
                    points.Add(new Point(width * 0.5, height * 0.25));
                    break;

                case ShapeType.LeftArrow:
                    points.Add(new Point(width * 0.5, 0));
                    points.Add(new Point(0, height * 0.5));
                    points.Add(new Point(width * 0.5, height));
                    points.Add(new Point(width * 0.5, height * 0.75));
                    points.Add(new Point(width, height * 0.75));
                    points.Add(new Point(width, height * 0.25));
                    points.Add(new Point(width * 0.5, height * 0.25));
                    break;

                case ShapeType.UpArrow:
                    points.Add(new Point(width * 0.5, 0));
                    points.Add(new Point(width, height * 0.5));
                    points.Add(new Point(width * 0.75, height * 0.5));
                    points.Add(new Point(width * 0.75, height));
                    points.Add(new Point(width * 0.25, height));
                    points.Add(new Point(width * 0.25, height * 0.5));
                    points.Add(new Point(0, height * 0.5));
                    break;

                case ShapeType.DownArrow:
                    points.Add(new Point(width * 0.5, height));
                    points.Add(new Point(width, height * 0.5));
                    points.Add(new Point(width * 0.75, height * 0.5));
                    points.Add(new Point(width * 0.75, 0));
                    points.Add(new Point(width * 0.25, 0));
                    points.Add(new Point(width * 0.25, height * 0.5));
                    points.Add(new Point(0, height * 0.5));
                    break;

                case ShapeType.FourPointStar:
                    points.Add(new Point(width * 0.5, 0));
                    points.Add(new Point(width * 0.62, height * 0.38));
                    points.Add(new Point(width, height * 0.5));
                    points.Add(new Point(width * 0.62, height * 0.62));
                    points.Add(new Point(width * 0.5, height));
                    points.Add(new Point(width * 0.38, height * 0.62));
                    points.Add(new Point(0, height * 0.5));
                    points.Add(new Point(width * 0.38, height * 0.38));
                    break;

                case ShapeType.FivePointStar:
                    points.Add(new Point(width * 0.5, 0));
                    points.Add(new Point(width * 0.62, height * 0.38));
                    points.Add(new Point(width, height * 0.39));
                    points.Add(new Point(width * 0.7, height * 0.62));
                    points.Add(new Point(width * 0.81, height));
                    points.Add(new Point(width * 0.5, height * 0.78));
                    points.Add(new Point(width * 0.19, height));
                    points.Add(new Point(width * 0.30, height * 0.62));
                    points.Add(new Point(0, height * 0.39));
                    points.Add(new Point(width * 0.38, height * 0.38));
                    break;

                case ShapeType.SixPointStar:
                    points.Add(new Point(width * 0.5, 0));
                    points.Add(new Point(width * 0.68, height * 0.25));
                    points.Add(new Point(width, height * 0.25));
                    points.Add(new Point(width * 0.84, height * 0.5));
                    points.Add(new Point(width, height * 0.75));
                    points.Add(new Point(width * 0.68, height * 0.75));
                    points.Add(new Point(width * 0.5, height));
                    points.Add(new Point(width * 0.32, height * 0.75));
                    points.Add(new Point(0, height * 0.75));
                    points.Add(new Point(width * 0.16, height * 0.5));
                    points.Add(new Point(0, height * 0.25));
                    points.Add(new Point(width * 0.32, height * 0.25));
                    break;

                case ShapeType.Heart:
                    // Simple heart approximation
                    points.Add(new Point(width / 2, height * 0.3));
                    points.Add(new Point(width * 0.9, 0));
                    points.Add(new Point(width, height * 0.5));
                    points.Add(new Point(width / 2, height));
                    points.Add(new Point(0, height * 0.5));
                    points.Add(new Point(width * 0.1, 0));
                    break;

                case ShapeType.Lightning:
                    points.Add(new Point(width * 0.4, 0));
                    points.Add(new Point(width * 0.1, height * 0.6));
                    points.Add(new Point(width * 0.4, height * 0.6));
                    points.Add(new Point(width * 0.3, height));
                    points.Add(new Point(width * 0.9, height * 0.3));
                    points.Add(new Point(width * 0.5, height * 0.3));
                    points.Add(new Point(width * 0.6, 0));
                    break;

                case ShapeType.CloudCallout:
                    // Ellipse-ish
                    for (int i = 0; i < 360; i += 45)
                    {
                        double rad = i * Math.PI / 180;
                        points.Add(new Point(width / 2 + (width / 2) * Math.Cos(rad), height / 2 + (height / 2) * Math.Sin(rad)));
                    }
                    break;

                // Fallback for others to Rectangle
                case ShapeType.RoundedRectCallout:
                case ShapeType.OvalCallout:
                    points.Add(new Point(0, 0));
                    points.Add(new Point(width, 0));
                    points.Add(new Point(width, height));
                    points.Add(new Point(0, height));
                    break;
            }

            return points;
        }
    }
}
