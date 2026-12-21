using CGUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGAlgorithms.Algorithms.ConvexHull
{
    public class QuickHull : Algorithm
    {
        public override void Run(List<Point> points, List<Line> lines, List<Polygon> polygons, ref List<Point> outPoints, ref List<Line> outLines, ref List<Polygon> outPolygons)
        {
            if (points == null || points.Count == 0) return;
            if(points.Count == 1)
            {
                outPoints.Add(points[0]);
                return;
            }

            var northemost = points[0];
            var southemost = points[0];
            var leftmost = points[0];
            var rightmost = points[0];
            foreach (var point in points)
            {
                if (point.X > rightmost.X)
                {
                    rightmost = point;
                }
                if (point.X < leftmost.X)
                {
                    leftmost = point;
                }
                if (point.Y > northemost.Y)
                {
                    northemost = point;
                }
                if (point.Y < southemost.Y)
                {
                    southemost = point;
                }
            }
            var sw = new List<Point>(); //  between Leftmost and Southemost (south-west)
            var se = new List<Point>(); //  between Southemost and Rightmost (south-east)
            var ne = new List<Point>(); //  between Rightmost and Northemost (north-east)
            var nw = new List<Point>(); //  between Northemost and Leftmost (north-west)

            foreach (var point in points)
            {
                
                if (point.Equals(leftmost) || point.Equals(southemost) ||
                    point.Equals(rightmost) || point.Equals(northemost))
                {
                    continue;
                }
                //ccw: leftmost → southemost → rightmost → northemost → leftmost
                if (HelperMethods.CheckTurn(leftmost.Vector(southemost), leftmost.Vector(point)) == 
                    Enums.TurnType.Right)
                {
                    sw.Add(point);
                }
                else if (HelperMethods.CheckTurn(southemost.Vector(rightmost), southemost.Vector(point)) ==
                    Enums.TurnType.Right)
                {
                    se.Add(point);
                }
                else if (HelperMethods.CheckTurn(rightmost.Vector(northemost), rightmost.Vector(point)) ==
                    Enums.TurnType.Right)
                {
                    ne.Add(point);
                }
                else if (HelperMethods.CheckTurn(northemost.Vector(leftmost), northemost.Vector(point)) ==
                    Enums.TurnType.Right)
                {
                    nw.Add(point);
                }

            }

            if (!leftmost.Equals(southemost)) QuickHullRecursion(leftmost, southemost, sw, ref outPoints);
            if (!southemost.Equals(rightmost)) QuickHullRecursion(southemost, rightmost, se, ref outPoints);
            if (!rightmost.Equals(northemost)) QuickHullRecursion(rightmost, northemost, ne, ref outPoints);
            if (!northemost.Equals(leftmost)) QuickHullRecursion(northemost, leftmost, nw, ref outPoints);
        }
        public void QuickHullRecursion(Point a, Point b, List<Point> points, ref List<Point> outPoints)
        {
            if (points.Count == 0)
            {
                outPoints.Add(a);
                return;
            }
            var maxDistance = double.MinValue;
            Point farthestPoint = null;
            foreach (var point in points)
            {
                var distance = Math.Abs(HelperMethods.CrossProduct(a.Vector(b), a.Vector(point)));
                if (distance > maxDistance)
                {
                    maxDistance = distance;
                    farthestPoint = point;
                }
            }
            var leftSet1 = new List<Point>(); // must be rightset1, but was confused while implementing
            var leftSet2 = new List<Point>(); // must be rightset2 too
            foreach (var point in points)
            {
                if (point.Equals(farthestPoint)) continue;
                if (HelperMethods.CheckTurn(a.Vector(farthestPoint), a.Vector(point))
                    == Enums.TurnType.Right)
                {
                    leftSet1.Add(point);
                }
                else if (HelperMethods.CheckTurn(farthestPoint.Vector(b), farthestPoint.Vector(point))
                    == Enums.TurnType.Right)
                {
                    leftSet2.Add(point);
                }
            }
            QuickHullRecursion(a, farthestPoint, leftSet1, ref outPoints);
            QuickHullRecursion(farthestPoint, b, leftSet2, ref outPoints);
        }

        public override string ToString()
        {
            return "Convex Hull - Quick Hull";
        }
    }
}
