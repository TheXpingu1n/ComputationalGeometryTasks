using CGUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGAlgorithms.Algorithms.ConvexHull
{
    public class JarvisMarch : Algorithm
    {
        public override void Run(List<Point> points, List<Line> lines, List<Polygon> polygons, ref List<Point> outPoints, ref List<Line> outLines, ref List<Polygon> outPolygons)
        {
            
            var minPoint = points[0];
        
            foreach (var p in points)
            {
                if(p.Y < minPoint.Y || (p.Y == minPoint.Y && p.X < minPoint.X))
                {
                    minPoint = p;
                }
                
            }
            outPoints.Add(minPoint);
            var v = minPoint; // my current point
            do
            {
                var s = minPoint; // my candidate
                foreach (var p in points)
                {
                    if (p.Equals(v)) continue; // skip the current point
                    if (s.Equals(v))
                    {
                        s = p; // make the candidate different to compare it with another point p next turn
                        continue;
                    }
                    
                    if(HelperMethods.CheckTurn(v.Vector(s), v.Vector(p)) == Enums.TurnType.Right)
                    {
                        s = p; // update the best candidate
                    }
                    else if(HelperMethods.CheckTurn(v.Vector(s), v.Vector(p)) == Enums.TurnType.Colinear)
                    {
                        
                        if (v.Vector(p).Magnitude() > v.Vector(s).Magnitude())
                        {
                            s = p;
                        }
                    }

                }
                if(s.Equals(minPoint)) break; // if we have returned to the starting point, we are done
                v = s; // update the current point to the best candidate
                outPoints.Add(s);

            } while (true);
           

        }

        public override string ToString()
        {
            return "Convex Hull - Jarvis March";
        }
    }
}
