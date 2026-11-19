using CGUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;


namespace CGAlgorithms.Algorithms.ConvexHull
{
    public class DivideAndConquer : Algorithm
    {
        public override void Run(List<Point> points, List<Line> lines, List<Polygon> polygons, ref List<Point> outPoints, ref List<Line> outLines, ref List<Polygon> outPolygons)
        {
            outPoints = new List<Point>();
            if (points == null || points.Count == 0)
                return;

            List<Point> sorted_points = new List<Point>(points);
            sorted_points.Sort((p1, p2) =>
            {
                if (p1.X != p2.X)
                    return p1.X.CompareTo(p2.X);
                return p1.Y.CompareTo(p2.Y);
            });

            // remove duplicate points
            List<Point> unique_points = new List<Point> { };
            unique_points.Add(sorted_points[0]);
            for (int i = 1; i < sorted_points.Count; i++)
            {
                if (sorted_points[i].X == sorted_points[i - 1].X && sorted_points[i].Y == sorted_points[i - 1].Y)
                    continue;

                unique_points.Add(sorted_points[i]);
            }

            outPoints = convexHull(unique_points);
        }

        private double Cross(Point x, Point y, Point z)
        {
            return (y.X - x.X) * (z.Y - x.Y) - (y.Y - x.Y) * (z.X - x.X);
        }

        private double distance_squared(Point x, Point y)
        {
            double dx = x.X - y.X;
            double dy = x.Y - y.Y;
            return dx * dx + dy * dy;
        }

        private List<Point> convexHull(List<Point> pts)
        {
            if (pts.Count <= 2)
                return pts;

            if (pts.Count == 3)
            {
                double c = Cross(pts[0], pts[1], pts[2]);
                if (Math.Abs(c) <= 1e-9) // if c == 0 (3 points are collinear)
                    return new List<Point> { pts[0], pts[2] };

                if (c < 0) // CW
                {
                    Point temp = pts[1];
                    pts[1] = pts[2];
                    pts[2] = temp;
                }
                return pts; // CCW
            }

            int mid = pts.Count / 2;
            List<Point> left = pts.GetRange(0, mid);
            List<Point> right = pts.GetRange(mid, pts.Count - mid);

            List<Point> hl = convexHull(left);
            List<Point> hr = convexHull(right);

            return Merge(hl, hr);
        }

        private bool CanMove(Point pivot, Point curr, Point next, int sign)
        {
            double c = Cross(pivot, curr, next) * sign;
            return c > 1e-9 || (Math.Abs(c) <= 1e-9 && distance_squared(pivot, next) > distance_squared(pivot, curr));
        }

        private (int, int) GetTangent(List<Point> hl, List<Point> hr, int a, int b, bool Upper)
        {
            int n = hl.Count, m = hr.Count;
            int dirA = Upper ? 1 : -1;
            int dirB = -dirA;

            while (1 == 1)
            {
                bool finish = true;
                while (CanMove(hr[b], hl[a], hl[(a + dirA + n) % n], -dirA))
                {
                    a += dirA + n;
                    a %= n;
                    finish = false;
                }
                while (CanMove(hl[a], hr[b], hr[(b + dirB + m) % m], -dirB))
                {
                    b += dirB + m;
                    b %= m;
                    finish = false;
                }
                if (finish) 
                    break;
            }
            return (a, b);
        }

        private List<Point> Merge(List<Point> hull_left, List<Point> hull_right)
        {

            int aHigh = 0, aLow = 0;
            for (int i = 1; i < hull_left.Count; i++)
            {
                if (hull_left[i].X > hull_left[aHigh].X || (hull_left[i].X == hull_left[aHigh].X && hull_left[i].Y > hull_left[aHigh].Y))
                    aHigh = i;
                if (hull_left[i].X > hull_left[aLow].X || (hull_left[i].X == hull_left[aLow].X && hull_left[i].Y < hull_left[aLow].Y))
                    aLow = i;
            }

            int bHigh = 0, bLow = 0;
            for (int i = 1; i < hull_right.Count; i++)
            {
                if (hull_right[i].X < hull_right[bHigh].X || (hull_right[i].X == hull_right[bHigh].X && hull_right[i].Y > hull_right[bHigh].Y))
                    bHigh = i;
                if (hull_right[i].X < hull_right[bLow].X || (hull_right[i].X == hull_right[bLow].X && hull_right[i].Y < hull_right[bLow].Y))
                    bLow = i;
            }

            var (upperA, upperB) = GetTangent(hull_left, hull_right, aHigh, bHigh, true);
            var (lowerA, lowerB) = GetTangent(hull_left, hull_right, aLow, bLow, false);


            List<Point> final_hull = new List<Point>();
            int idx = upperA;
            while (true)
            {
                final_hull.Add(hull_left[idx]);
                if (idx == lowerA) break;
                idx = (idx + 1) % hull_left.Count;
            }

            idx = lowerB;
            while (true)
            {
                final_hull.Add(hull_right[idx]);
                if (idx == upperB) break;
                idx = (idx + 1) % hull_right.Count;
            }

            return final_hull;
        }

        public override string ToString()
        {
            return "Convex Hull - Divide & Conquer";
        }
    }
}