using CGUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGAlgorithms.Algorithms.ConvexHull
{
    public class ExtremePoints : Algorithm
    {
        public override void Run(List<Point> points, List<Line> lines, List<Polygon> polygons, ref List<Point> outPoints, ref List<Line> outLines, ref List<Polygon> outPolygons)
        {

            foreach (var p in points)
            {
                bool isExtreme = true;
                foreach (var a in points)
                {
                    foreach (var b in points)
                    {
                        foreach (var c in points)
                        {
                            if (!p.Equals(a) && !p.Equals(b) && !p.Equals(c) && !a.Equals(b) && !a.Equals(c) && !b.Equals(c))
                            {
                                var cross_product = Math.Abs(HelperMethods.CrossProduct(a.Vector(b), a.Vector(c)));
                                if (cross_product > Constants.Epsilon
                                    && (HelperMethods.PointInTriangle(p, a, b, c) == Enums.PointInPolygon.Inside
                                    || HelperMethods.PointInTriangle(p, a, b, c) == Enums.PointInPolygon.OnEdge))
                                {
                                    isExtreme = false;
                                    break;
                                }
                            }

                        }
                        if(!isExtreme)
                        {
                            break;
                        }
                    }
                    if (!isExtreme)
                    {
                        break;
                    }
                }
                if (isExtreme &&!outPoints.Contains(p))
                {
                    outPoints.Add(p);
                }
            }
            return;
        }

        public override string ToString()
        {
            return "Convex Hull - Extreme Points";
        }
    }
}
