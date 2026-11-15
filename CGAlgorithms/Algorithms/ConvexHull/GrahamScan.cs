using CGUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGAlgorithms.Algorithms.ConvexHull
{
    public class GrahamScan : Algorithm
    {
        public override void Run(List<Point> points, List<Line> lines, List<Polygon> polygons, ref List<Point> outPoints, ref List<Line> outLines, ref List<Polygon> outPolygons)
        {
            if (points == null || points.Count == 0)
            {
                return;
            }

            if (points.Count == 1)
            {
                outPoints.Add(points[0]);
                return;
            }

            // find the lower point
            Point lower = points[0];
            foreach (var p in points)
            {
                if (p.Y < lower.Y || (p.Y == lower.Y && p.X < lower.X)) 
                {
                    lower = p;
                }
            }

            // store other points
            List<Point> sortedPoints = new List<Point>();
            foreach (var p in points)
            {
                if (!p.Equals(lower))
                {
                    sortedPoints.Add(p);
                }
            }

            // sort the points by angle
            sortedPoints.Sort((p1, p2) =>
            {
                var turn = HelperMethods.CheckTurn(lower.Vector(p1), lower.Vector(p2));
                if (turn == Enums.TurnType.Left)
                {
                    return -1;
                }
                if (turn == Enums.TurnType.Right)
                {
                    return 1;
                }

                double d1 = lower.Vector(p1).Magnitude();
                double d2 = lower.Vector(p2).Magnitude();

                if (d1 < d2)
                {
                    return -1;
                }
                if (d1 > d2)
                {
                    return 1;
                }
                return 0;
            });

            // stack of the convex hull
            List<Point> hull = new List<Point>();
            hull.Add(lower);

            if (sortedPoints.Count > 0)
            {
                hull.Add(sortedPoints[0]);
            }

            for (int i = 1; i < sortedPoints.Count; i++) 
            {
                Point current = sortedPoints[i];

                while(hull.Count >= 2)
                {
                    Point last = hull[hull.Count - 1];
                    Point before_last = hull[hull.Count - 2];

                    var turn = HelperMethods.CheckTurn(before_last.Vector(last), before_last.Vector(current));
                    if (turn == Enums.TurnType.Left)
                    {
                        break;
                    }
                    hull.RemoveAt(hull.Count - 1);
                }
                hull.Add(current);
            }

            foreach (Point p in hull)
            {
                outPoints.Add(p);
            }
        }


        public override string ToString()
        {
            return "Convex Hull - Graham Scan";
        }
    }
}
