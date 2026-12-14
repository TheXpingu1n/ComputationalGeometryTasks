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
            if (outLines == null)
            {
                outLines = new List<CGUtilities.Line>();
            }

            if (polygons == null)
            {
                return;
            }

            foreach (Polygon poly in polygons)
            {
                if (poly == null || poly.lines == null || poly.lines.Count < 3)
                {
                    continue;
                }

                // keep original polygon edges in the output
                outLines.AddRange(poly.lines);

                if (poly.lines.Count < 4)
                {
                    continue; // already monotone
                }

                Point[] V = poly.lines.Select(l => l.Start).ToArray();
                int n = V.Length;

                // orient counter-clockwise using bottom-leftmost vertex
                int minIdx = 0;
                for (int i = 1; i < n; i++)
                {
                    if (V[i].Y < V[minIdx].Y || (Math.Abs(V[i].Y - V[minIdx].Y) < Constants.Epsilon && V[i].X < V[minIdx].X))
                    {
                        minIdx = i;
                    }
                }
                int pMin = (minIdx - 1 + n) % n;
                int nMin = (minIdx + 1) % n;
                if (HelperMethods.CheckTurn(new Line(V[pMin], V[minIdx]), V[nMin]) == Enums.TurnType.Right)
                {
                    Array.Reverse(V);
                }

                double currentY = double.PositiveInfinity;

                bool Above(Point a, Point b)
                {
                    if (Math.Abs(a.Y - b.Y) < Constants.Epsilon)
                    {
                        return a.X < b.X;
                    }
                    return a.Y > b.Y;
                }

                double XAt(int e, double y)
                {
                    Point a = V[e], b = V[(e + 1) % n];
                    if (Math.Abs(a.Y - b.Y) < Constants.Epsilon)
                    {
                        return Math.Min(a.X, b.X);
                    }
                    return a.X + (y - a.Y) * (b.X - a.X) / (b.Y - a.Y);
                }

                int CompareEdges(int e, int f)
                {
                    if (e == f)
                    {
                        return 0;
                    }

                    double xe = XAt(e, currentY);
                    double xf = XAt(f, currentY);

                    if (Math.Abs(xe - xf) < Constants.Epsilon)
                    {
                        // break ties slightly below currentY along sweep direction
                        double yProbe = currentY - 1e-4;
                        xe = XAt(e, yProbe);
                        xf = XAt(f, yProbe);
                    }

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

                // status structure (treap)
                int[] tL = new int[n];
                int[] tR = new int[n];
                int[] tPri = new int[n];
                bool[] inTree = new bool[n];

                int root = -1;
                Random rnd = new Random(12345);

                void TSplit(int t, int key, out int l, out int r)
                {
                    if (t == -1)
                    {
                        l = -1;
                        r = -1;
                        return;
                    }
                    if (CompareEdges(t, key) < 0)
                    {
                        int a, b;
                        TSplit(tR[t], key, out a, out b);
                        tR[t] = a;
                        l = t;
                        r = b;
                    }
                    else
                    {
                        int a, b;
                        TSplit(tL[t], key, out a, out b);
                        tL[t] = b;
                        l = a;
                        r = t;
                    }
                }

                int TMerge(int a, int b)
                {
                    if (a == -1) return b;
                    if (b == -1) return a;

                    if (tPri[a] > tPri[b])
                    {
                        tR[a] = TMerge(tR[a], b);
                        return a;
                    }
                    tL[b] = TMerge(a, tL[b]);
                    return b;
                }

                int TRemove(int t, int target)
                {
                    if (t == -1) return -1;
                    if (t == target)
                    {
                        return TMerge(tL[t], tR[t]);
                    }
                    if (CompareEdges(target, t) < 0)
                    {
                        tL[t] = TRemove(tL[t], target);
                    }
                    else
                    {
                        tR[t] = TRemove(tR[t], target);
                    }
                    return t;
                }

                void TInsert(int e)
                {
                    if (inTree[e]) return;
                    tL[e] = -1;
                    tR[e] = -1;
                    tPri[e] = rnd.Next();
                    int a, b;
                    TSplit(root, e, out a, out b);
                    root = TMerge(TMerge(a, e), b);
                    inTree[e] = true;
                }

                void TDelete(int e)
                {
                    if (!inTree[e]) return;
                    root = TRemove(root, e);
                    inTree[e] = false;
                }

                int TFindLeft(Point p)
                {
                    int best = -1;
                    int t = root;
                    while (t != -1)
                    {
                        if (XAt(t, p.Y) < p.X - Constants.Epsilon)
                        {
                            best = t;
                            t = tR[t];
                        }
                        else
                        {
                            t = tL[t];
                        }
                    }
                    return best;
                }

                const int START = 0, SPLIT = 1, END = 2, MERGE = 3, REGULAR = 4;
                int[] type = new int[n];

                for (int i = 0; i < n; i++)
                {
                    int p = (i - 1 + n) % n;
                    int nx = (i + 1) % n;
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

                int[] order = Enumerable.Range(0, n).ToArray();
                Array.Sort(order, (a, b) =>
                {
                    if (a == b) return 0;
                    if (Above(V[a], V[b])) return -1;
                    if (Above(V[b], V[a])) return 1;
                    return 0;
                });

                int[] helper = new int[n];
                for (int i = 0; i < n; i++)
                {
                    helper[i] = -1;
                }

                foreach (int i in order)
                {
                    currentY = V[i].Y;
                    int prev = (i - 1 + n) % n;
                    int j;

                    switch (type[i])
                    {
                        case START:
                            TInsert(i);
                            helper[i] = i;
                            break;

                        case END:
                            if (helper[prev] != -1 && type[helper[prev]] == MERGE)
                            {
                                outLines.Add(new Line(V[i], V[helper[prev]]));
                            }
                            TDelete(prev);
                            break;

                        case SPLIT:
                            j = TFindLeft(V[i]);
                            if (j >= 0 && helper[j] != -1)
                            {
                                outLines.Add(new Line(V[i], V[helper[j]]));
                                helper[j] = i;
                            }
                            TInsert(i);
                            helper[i] = i;
                            break;

                        case MERGE:
                            if (helper[prev] != -1 && type[helper[prev]] == MERGE)
                            {
                                outLines.Add(new Line(V[i], V[helper[prev]]));
                            }
                            TDelete(prev);
                            j = TFindLeft(V[i]);
                            if (j >= 0 && helper[j] != -1)
                            {
                                if (type[helper[j]] == MERGE)
                                {
                                    outLines.Add(new Line(V[i], V[helper[j]]));
                                }
                                helper[j] = i;
                            }
                            break;

                        case REGULAR:
                            if (Above(V[prev], V[i]))
                            {
                                if (helper[prev] != -1 && type[helper[prev]] == MERGE)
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
                                if (j >= 0 && helper[j] != -1)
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
