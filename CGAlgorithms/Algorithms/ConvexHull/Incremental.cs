using CGUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGAlgorithms.Algorithms.ConvexHull
{
    public class Incremental : Algorithm
    {
        // Stores a hull point with its polar angle around the center
        class Node : IComparable<Node>
        {
            public Point P;
            public double Angle;

            public Node(Point p, double angle)
            {
                P = p;
                Angle = angle;
            }

            public int CompareTo(Node other)
            {
                return Angle.CompareTo(other.Angle);
            }
        }

        public override void Run(List<Point> points, List<Line> lines, List<Polygon> polygons, ref List<Point> outPoints, ref List<Line> outLines, ref List<Polygon> outPolygons)
        {
            outPoints = new List<Point>();

            if (points == null || points.Count == 0)
                return;

            // Initialization: find 3 non-collinear points (p1, p2, p3)
            Point p1 = points[0];
            int idx2 = -1, idx3 = -1;

            for (int i = 1; i < points.Count; i++)
            {
                if (points[i].X != p1.X || points[i].Y != p1.Y)
                {
                    idx2 = i;
                    break;
                }
            }

            if (idx2 == -1)
            {
                outPoints.Add(p1);
                return;
            }

            Point p2 = points[idx2];
            for (int i = idx2 + 1; i < points.Count; i++)
            {
                if (Math.Abs(Cross(p1, p2, points[i])) > 1e-9)
                {
                    idx3 = i;
                    break;
                }
            }

           
            if (idx3 == -1)
            {
                Point minP = p1, maxP = p1;
                for (int i = 1; i < points.Count; i++)
                {
                    if (points[i].X < minP.X || (points[i].X == minP.X && points[i].Y < minP.Y)) 
                        minP = points[i];
                    if (points[i].X > maxP.X || (points[i].X == maxP.X && points[i].Y > maxP.Y)) 
                        maxP = points[i];
                }
                outPoints.Add(minP);
                outPoints.Add(maxP);
                return;
            }

            Point p3 = points[idx3];

            // Fixed point inside the polygon (centroid)
            double cenX = (p1.X + p2.X + p3.X) / 3.0;
            double cenY = (p1.Y + p2.Y + p3.Y) / 3.0;

            // Balanced BST storing hull vertices in CCW order
            SortedSet<Node> hull = new SortedSet<Node>();
            hull.Add(new Node(p1, GetAngle(p1, cenX, cenY)));
            hull.Add(new Node(p2, GetAngle(p2, cenX, cenY)));
            hull.Add(new Node(p3, GetAngle(p3, cenX, cenY)));

            
            for (int i = 1; i < points.Count; i++)
            {
                if (i == idx2 || i == idx3)
                    continue;

                Point p = points[i];
                Node cur = new Node(p, GetAngle(p, cenX, cenY));
                bool replaced = false;

                // another hull vertex has the exact same angle
                if (hull.Contains(cur))
                {
                    Node old = hull.GetViewBetween(cur, cur).Min;
                    if (distance_squared(p, cenX, cenY) <= distance_squared(old.P, cenX, cenY))
                        continue;

                    hull.Remove(old);
                    replaced = true;
                }

              
                Node pl = Prev(hull, cur);
                Node pr = Next(hull, cur);

                // If p is inside or on the edge pl -> pr, skip it
                if (!replaced && Cross(pl.P, pr.P, p) >= -1e-9)
                    continue;

                // Walk backwards to find supporting point pl
                while (hull.Count > 2)
                {
                    Node before = Prev(hull, pl);
                    if (Cross(before.P, pl.P, p) <= 1e-9)
                    {
                        hull.Remove(pl);
                        pl = before;
                    }
                    else
                        break;
                }

                // Walk forwards to find supporting point pr
                while (hull.Count > 2)
                {
                    Node after = Next(hull, pr);
                    if (Cross(pr.P, after.P, p) <= 1e-9)
                    {
                        hull.Remove(pr);
                        pr = after;
                    }
                    else break;
                }

              
                hull.Add(cur);
            }

            foreach (Node n in hull)
                outPoints.Add(n.P);
        }

        double GetAngle(Point p, double cx, double cy)
        {
            double a = Math.Atan2(p.Y - cy, p.X - cx);
            return a < 0 ? a + 2 * Math.PI : a;
        }

        double Cross(Point a, Point b, Point c)
        {
            return (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
        }

        double distance_squared(Point p, double cx, double cy)
        {
            double dx = p.X - cx, dy = p.Y - cy;
            return dx * dx + dy * dy;
        }

        Node Prev(SortedSet<Node> hull, Node n)
        {
            if (n.Angle <= hull.Min.Angle) 
                return hull.Max;
            bool existed = hull.Remove(n);
            Node res = hull.GetViewBetween(hull.Min, n).Max;
            if (existed)
                hull.Add(n);
            return res;
        }

        Node Next(SortedSet<Node> hull, Node n)
        {
            if (n.Angle >= hull.Max.Angle) return hull.Min;
            bool existed = hull.Remove(n);
            Node res = hull.GetViewBetween(n, hull.Max).Min;
            if (existed)
                hull.Add(n);
            return res;
        }

        public override string ToString()
        {
            return "Convex Hull - Incremental";
        }
    }
}
