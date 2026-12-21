using CGUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGAlgorithms.Algorithms.ConvexHull
{
    public class ExtremeSegments : Algorithm
    {
        public override void Run(List<Point> points, List<Line> lines, List<Polygon> polygons, ref List<Point> outPoints, ref List<Line> outLines, ref List<Polygon> outPolygons)
        {
            if (points.Count == 0)
                return;
            else if (points.Count == 1)
            {
                outPoints.Add(points[0]);
                return;
            }
            else if (points.Count == 2)
            {
                outPoints.Add(points[0]);
                outPoints.Add(points[1]);
                return;
            }
                foreach (var p in points)
                {
                    foreach (var q in points)
                    {
                        int r_cnt = 0;
                        int l_cnt = 0;
                        if (p.Equals(q))
                            continue;
                        bool isColinearOutLine = false;
                        foreach (var k in points)
                        {
                            if (!p.Equals(k) && !q.Equals(k))
                            {

                                if (HelperMethods.CheckTurn(p.Vector(q), p.Vector(k)) == Enums.TurnType.Right)
                                {
                                    r_cnt++;
                                }
                                else if (HelperMethods.CheckTurn(p.Vector(q), p.Vector(k)) == Enums.TurnType.Left)
                                {
                                    l_cnt++;
                                }
                                else if (HelperMethods.CheckTurn(p.Vector(q), p.Vector(k)) == Enums.TurnType.Colinear
                                    && !HelperMethods.PointOnSegment(k, p, q))
                                {
                                    isColinearOutLine = true;
                                    break;
                                }


                            }
                        }
                        if (isColinearOutLine)
                            continue;
                        if ((r_cnt == 0 || l_cnt == 0))
                        {
                            if (!outPoints.Contains(p))
                                outPoints.Add(p);
                            if (!outPoints.Contains(q))
                                outPoints.Add(q);
                        }
                    }
                }
            return;  
            // n^3
        }

        public override string ToString()
        {
            return "Convex Hull - Extreme Segments";
        }
    }
}
