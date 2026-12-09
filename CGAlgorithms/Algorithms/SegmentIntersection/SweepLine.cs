using System;
using System.Collections.Generic;
using CGUtilities;

namespace CGAlgorithms.Algorithms.SegmentIntersection
{
    class SweepLine : Algorithm
    {
        private const int MinBound = -1;
        private const int MaxBound = int.MaxValue;

        private struct Event : IComparable<Event>
        {
            public Point Pt;
            public int Type; // Start, Intersection, End
            public int Seg1, Seg2;

            public Event(Point pt, int type, int seg1, int seg2 = 0)
            {
                Pt = pt; Type = type; Seg1 = seg1; Seg2 = seg2;
            }

            public int CompareTo(Event other)
            {
                int c = Pt.X.CompareTo(other.Pt.X);
                if (c != 0) return c;
                c = Pt.Y.CompareTo(other.Pt.Y);
                if (c != 0) return c;
                if (Type != other.Type) return Type.CompareTo(other.Type);
                return Seg1 != other.Seg1 ? Seg1.CompareTo(other.Seg1) : Seg2.CompareTo(other.Seg2);
            }
        }

        private Line[] segs;
        private double sweepX, sweepY;
        private bool afterEvent;
        private SortedSet<Event> events;
        private SortedSet<int> status;
        private HashSet<Tuple<int, int>> testedPairs;

        public override void Run(List<Point> points, List<Line> lines, List<Polygon> polygons,
            ref List<Point> outPoints, ref List<Line> outLines, ref List<Polygon> outPolygons)
        {
            if (lines == null || lines.Count < 2) return;

            int n = lines.Count;
            segs = new Line[n + 1]; // 1-based
            events = new SortedSet<Event>();
            testedPairs = new HashSet<Tuple<int, int>>();
            status = new SortedSet<int>(Comparer<int>.Create(CompareSegments));

            for (int i = 1; i <= n; i++)
            {
                Point p1 = lines[i - 1].Start, p2 = lines[i - 1].End;
                bool flip = p1.X > p2.X || (Math.Abs(p1.X - p2.X) < 1e-9 && p1.Y > p2.Y);
                segs[i] = flip ? new Line(p2, p1) : new Line(p1, p2);

                events.Add(new Event(segs[i].Start, 0, i));
                events.Add(new Event(segs[i].End, 2, i));
            }

            while (events.Count > 0)
            {
                Event ev = events.Min;
                events.Remove(ev);
                sweepX = ev.Pt.X;
                sweepY = ev.Pt.Y;

                if (ev.Type == 0) // Left endpoint
                {
                    afterEvent = true;
                    int above = GetAbove(ev.Seg1);
                    int below = GetBelow(ev.Seg1);
                    status.Add(ev.Seg1);

                    CheckIntersection(ev.Seg1, above, ev.Pt);
                    CheckIntersection(ev.Seg1, below, ev.Pt);
                }
                else if (ev.Type == 2) // Right endpoint
                {
                    afterEvent = false;
                    RemoveSeg(ev.Seg1);
                    CheckIntersection(GetBelow(ev.Seg1), GetAbove(ev.Seg1), ev.Pt);
                }
                else // Intersection
                {
                    AddUniquePoint(outPoints, ev.Pt);

                    // Collect all segments intersecting at this exact point
                    HashSet<int> bundle = new HashSet<int> { ev.Seg1, ev.Seg2 };
                    while (events.Count > 0 && events.Min.Type == 1 && events.Min.Pt.Equals(ev.Pt))
                    {
                        Event samePtEv = events.Min;
                        events.Remove(samePtEv);
                        bundle.Add(samePtEv.Seg1);
                        bundle.Add(samePtEv.Seg2);
                    }

                    // Remove before crossing, then re-insert after so their slope order flips
                    afterEvent = false;
                    List<int> removed = new List<int>();
                    foreach (int segId in bundle)
                    {
                        if (RemoveSeg(segId))
                            removed.Add(segId);
                    }

                    afterEvent = true;
                    if (removed.Count > 0)
                    {
                        int upper = removed[0];
                        int lower = removed[0];
                        for (int i = 1; i < removed.Count; i++)
                        {
                            if (CompareSegments(removed[i], upper) > 0) upper = removed[i];
                            if (CompareSegments(removed[i], lower) < 0) lower = removed[i];
                        }

                        int above = GetAbove(upper);
                        int below = GetBelow(lower);
                        foreach (int segId in removed)
                            status.Add(segId);

                        CheckIntersection(upper, above, ev.Pt);
                        CheckIntersection(lower, below, ev.Pt);
                    }
                }
            }
        }

        private int CompareSegments(int a, int b)
        {
            if (a == b) return 0;
            if (a == MinBound || b == MaxBound) return -1;
            if (a == MaxBound || b == MinBound) return 1;

            double ya = GetY(segs[a], sweepX), yb = GetY(segs[b], sweepX);
            if (Math.Abs(ya - yb) > 1e-9) return ya.CompareTo(yb);

            double sa = GetSlope(segs[a]), sb = GetSlope(segs[b]);
            if (sa != sb && Math.Abs(sa - sb) > 1e-9)
            {
                bool useAfter = ya < sweepY - 1e-9 || (Math.Abs(ya - sweepY) <= 1e-9 && afterEvent);
                return useAfter ? sa.CompareTo(sb) : sb.CompareTo(sa);
            }
            return a.CompareTo(b);
        }

        private bool RemoveSeg(int id)
        {
            if (status.Remove(id)) return true;
            afterEvent = !afterEvent;
            bool ok = status.Remove(id);
            afterEvent = !afterEvent;
            if (!ok) ok = status.RemoveWhere(x => x == id) > 0;
            return ok;
        }

        // Works when segId is not currently inside 'status'
        private int GetAbove(int segId) => status.GetViewBetween(segId, MaxBound).Min;
        private int GetBelow(int segId) => status.GetViewBetween(MinBound, segId).Max;

        private void CheckIntersection(int a, int b, Point currentPt)
        {
            if (a == 0 || b == 0) return;
            var pair = Tuple.Create(Math.Min(a, b), Math.Max(a, b));
            if (!testedPairs.Add(pair)) return;

            Point hit = GetIntersection(segs[a], segs[b]);
            if (hit != null && (hit.X > currentPt.X + 1e-9 || (Math.Abs(hit.X - currentPt.X) <= 1e-9 && hit.Y >= currentPt.Y - 1e-9)))
                events.Add(new Event(hit, 1, a, b));
        }

        private double GetY(Line seg, double x)
        {
            double dx = seg.End.X - seg.Start.X;
            return Math.Abs(dx) < 1e-9 ? sweepY : seg.Start.Y + (seg.End.Y - seg.Start.Y) * (x - seg.Start.X) / dx;
        }

        private double GetSlope(Line seg)
        {
            double dx = seg.End.X - seg.Start.X;
            return Math.Abs(dx) < 1e-9 ? double.PositiveInfinity : (seg.End.Y - seg.Start.Y) / dx;
        }

        private Point GetIntersection(Line a, Line b)
        {
            Point d1 = a.Start.Vector(a.End), d2 = b.Start.Vector(b.End);
            double det = HelperMethods.CrossProduct(d1, d2);
            if (Math.Abs(det) < 1e-9)
            {
                if (a.End.Equals(b.Start)) return a.End;
                if (b.End.Equals(a.Start)) return b.End;
                return null;
            }

            Point diff = a.Start.Vector(b.Start);
            double t = HelperMethods.CrossProduct(diff, d2) / det;
            double u = HelperMethods.CrossProduct(diff, d1) / det;

            if (t < -1e-9 || t > 1 + 1e-9 || u < -1e-9 || u > 1 + 1e-9) return null;
            return new Point(a.Start.X + t * d1.X, a.Start.Y + t * d1.Y);
        }

        private void AddUniquePoint(List<Point> outPoints, Point p)
        {
            for (int i = outPoints.Count - 1; i >= 0 && p.X - outPoints[i].X <= Constants.Epsilon; i--)
                if (outPoints[i].Equals(p)) return;
            outPoints.Add(p);
        }

        public override string ToString()
        {
            return "Sweep Line";
        }
    }
}
