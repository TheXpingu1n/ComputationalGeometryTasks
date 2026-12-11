using CGUtilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGAlgorithms.Algorithms.PolygonTriangulation
{
    class MonotonePartitioning : Algorithm
    {
        public override void Run(List<CGUtilities.Point> points, List<CGUtilities.Line> lines, List<CGUtilities.Polygon> polygons, ref List<CGUtilities.Point> outPoints, ref List<CGUtilities.Line> outLines, ref List<CGUtilities.Polygon> outPolygons)
        {

            if (polygons == null)
            { 
                return; 
            }

            foreach (Polygon poly in polygons)
            {
                if (poly == null || poly.lines == null || poly.lines.Count < 4)
                    continue; // triangle is already monotone

                // vertices counter-clockwise
                List<Point> verts = poly.lines.Select(l => l.Start).ToList();
                int n = verts.Count;

                double area = 0;
                for (int i = 0; i < n; i++)
                {
                    area += HelperMethods.CrossProduct(verts[i], verts[(i + 1) % n]);
                }

                if (area < 0)
                {
                    verts.Reverse();
                }
                Point[] V = verts.ToArray();


                // a is above b: higher Y, or same Y and smaller X
                bool Above(Point a, Point b)
                {
                    if (Math.Abs(a.Y - b.Y) < Constants.Epsilon)
                    {
                        return a.X < b.X;
                    }
                    return a.Y > b.Y;
                }

                // x of edge e (V[e] -> V[e+1]) at height y
                double XAt(int e, double y)
                {
                    Point a = V[e], b = V[(e + 1) % n];
                    if (Math.Abs(a.Y - b.Y) < Constants.Epsilon)
                    {
                        return Math.Min(a.X, b.X);
                    }
                    return a.X + (y - a.Y) * (b.X - a.X) / (b.Y - a.Y);
                }

                // order of two edges living in the status structure at the same time
                int CompareEdges(int e, int f)
                {
                    if (e == f)
                    { 
                        return 0; 
                    }

                    Point ea = V[e];
                    Point eb = V[(e + 1) % n];
                    Point fa = V[f], fb = V[(f + 1) % n];

                    double low = Math.Max(Math.Min(ea.Y, eb.Y), Math.Min(fa.Y, fb.Y));
                    double high = Math.Min(Math.Max(ea.Y, eb.Y), Math.Max(fa.Y, fb.Y));

                    double y = (low + high) / 2;
                    double xe = XAt(e, y), xf = XAt(f, y);

                    if (xe < xf - Constants.Epsilon)
                    {
                        return -1;
                    }
                    if (xe > xf + Constants.Epsilon)
                    {
                        return 1;
                    }
                    return e.CompareTo(f);
                }

                // treap
                int[] tL = new int[n];
                int[] tR = new int[n];
                int[] tPri = new int[n];

                int root = -1;
                Random rnd = new Random(12345);

                void TSplit(int t, int key, out int l, out int r)
                {
                    if (t == -1) 
                    {
                        l = -1; r = -1;
                        return; 
                    }
                    if (CompareEdges(t, key) < 0)
                    {
                        int a, b;
                        TSplit(tR[t], key, out a, out b);
                        tR[t] = a; l = t; r = b;
                    }
                    else
                    {
                        int a, b;
                        TSplit(tL[t], key, out a, out b);
                        tL[t] = b; l = a; r = t;
                    }
                }

                int TMerge(int a, int b)
                {
                    if (a == -1)
                    {
                        return b;
                    }
                    if (b == -1)
                    {
                        return a;
                    }
                    if (tPri[a] > tPri[b]) 
                    {
                        tR[a] = TMerge(tR[a], b);
                        return a; 
                    }
                    tL[b] = TMerge(a, tL[b]);
                    return b;
                }

                int TRemoveMin(int t)
                {
                    if (tL[t] == -1)
                    {
                        return tR[t];
                    }
                    tL[t] = TRemoveMin(tL[t]);
                    return t;
                }

                void TInsert(int e)
                {
                    tL[e] = -1; tR[e] = -1; tPri[e] = rnd.Next();
                    int a, b;
                    TSplit(root, e, out a, out b);
                    root = TMerge(TMerge(a, e), b);
                }

                void TDelete(int e)
                {
                    int a, b;
                    TSplit(root, e, out a, out b);   // a: < e, b: >= e
                    if (b != -1)
                    {
                        int m = b;
                        while (tL[m] != -1) m = tL[m];
                        if (m == e)
                        {
                            b = TRemoveMin(b);
                        }
                    }
                    root = TMerge(a, b);
                }

                // edge directly to the left of point p (-1 if none)
                int TFindLeft(Point p)
                {
                    int best = -1;
                    int t = root;
                    while (t != -1)
                    {
                        if (XAt(t, p.Y) < p.X - Constants.Epsilon)
                        {
                            best = t; t = tR[t];
                        }
                        else
                        {
                            t = tL[t];
                        }
                    }
                    return best;
                }

                // classify vertices: 0 start, 1 split, 2 end, 3 merge, 4 regular
                const int START = 0, SPLIT = 1, END = 2, MERGE = 3, REGULAR = 4;
                int[] type = new int[n];
                
                for (int i = 0; i < n; i++)
                {
                    int p = (i - 1 + n) % n, nx = (i + 1) % n;
                    bool prevAbove = Above(V[p], V[i]);
                    bool nextAbove = Above(V[nx], V[i]);
                    bool convex = HelperMethods.CheckTurn(new Line(V[p], V[i]), V[nx]) == Enums.TurnType.Left;

                    if (!prevAbove && !nextAbove)
                    {
                        type[i] = convex ? START : SPLIT;
                    }
                    else if (prevAbove && nextAbove)
                    {
                        type[i] = convex ? END : MERGE;
                    }
                    else
                    {
                        type[i] = REGULAR;
                    }
                }

                // event queue: top to bottom
                int[] order = Enumerable.Range(0, n).ToArray();
                Array.Sort(order, (a, b) =>
                {
                    if (a == b)
                    {
                        return 0;
                    }
                    if (Above(V[a], V[b]))
                    {
                        return -1;
                    }
                    if (Above(V[b], V[a]))
                    {
                        return 1;
                    }
                    return 0;
                });

                // sweep
                int[] helper = new int[n];
                for (int i = 0; i < n; i++)
                {
                    helper[i] = -1;
                }

                foreach (int i in order)
                {
                    int prev = (i - 1 + n) % n;
                    int j;

                    switch (type[i])
                    {
                        case START:
                            TInsert(i);
                            helper[i] = i;
                            break;

                        case END:
                            if (type[helper[prev]] == MERGE)
                            {
                                outLines.Add(new Line(V[i], V[helper[prev]]));
                            }
                            TDelete(prev);
                            break;

                        case SPLIT:
                            j = TFindLeft(V[i]);
                            if (j >= 0)
                            {
                                outLines.Add(new Line(V[i], V[helper[j]]));
                                helper[j] = i;
                            }
                            TInsert(i);
                            helper[i] = i;
                            break;

                        case MERGE:
                            if (type[helper[prev]] == MERGE)
                            {
                                outLines.Add(new Line(V[i], V[helper[prev]]));
                            }
                            TDelete(prev);
                            j = TFindLeft(V[i]);
                            if (j >= 0)
                            {
                                if (type[helper[j]] == MERGE)
                                {
                                    outLines.Add(new Line(V[i], V[helper[j]]));
                                }
                                helper[j] = i;
                            }
                            break;

                        case REGULAR:
                            if (Above(V[prev], V[i])) // interior is to the right of V[i]
                            {
                                if (type[helper[prev]] == MERGE)
                                {
                                    outLines.Add(new Line(V[i], V[helper[prev]]));
                                }
                                TDelete(prev);
                                TInsert(i);
                                helper[i] = i;
                            }
                            else
                            {
                                j = TFindLeft(V[i]);
                                if (j >= 0)
                                {
                                    if (type[helper[j]] == MERGE)
                                    {
                                        outLines.Add(new Line(V[i], V[helper[j]]));
                                    }
                                    helper[j] = i;
                                }
                            }
                            break;
                    }
                }
            }
        }
        

        public override string ToString()
        {
            return "Monotone Partitioning";
        }
    }
}
