using CGUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CGAlgorithms.Algorithms.PolygonTriangulation
{
    class SubtractingEars : Algorithm
    {
        public override void Run(List<CGUtilities.Point> points, List<CGUtilities.Line> lines, List<CGUtilities.Polygon> polygons, ref List<CGUtilities.Point> outPoints, ref List<CGUtilities.Line> outLines, ref List<CGUtilities.Polygon> outPolygons)
        {
            if (polygons.Count == 0)
            {
                return;
            }
            if (polygons[0].lines.Count <= 3)
            {
                return;
            }

            List<Line> polyLines = new List<Line>(polygons[0].lines);

            // remove collinear points
            for (int i = 0; i < polyLines.Count && polyLines.Count > 3; ++i)
            {
                int next_idx = (i + 1) % polyLines.Count;
                Point prev_point = polyLines[i].Start;
                Point next_point = polyLines[next_idx].End;

                if (HelperMethods.CheckTurn(polyLines[i], next_point) == Enums.TurnType.Colinear)
                {
                    Line merged = new Line(prev_point, next_point);
                    if (i == polyLines.Count - 1)
                    {
                        polyLines.RemoveAt(i);
                        polyLines[0] = merged;
                    }
                    else
                    {
                        polyLines[i] = merged;
                        polyLines.RemoveAt(next_idx);
                    }
                    --i;
                }
            }

            if (polyLines.Count <= 3)
            {
                return;
            }

            int num_of_lines = polyLines.Count;

            // polygon direction (CCW vs CW) using the bottom-leftmost vertex
            Point minPoint = polyLines[0].Start;
            int minPoint_idx = 0;
            bool min_start_or_end = true; // true for start, false for end

            for (int i = 0; i < num_of_lines; ++i)
            {
                if (minPoint.Y > polyLines[i].Start.Y ||
                  (minPoint.Y == polyLines[i].Start.Y && minPoint.X > polyLines[i].Start.X))
                {
                    minPoint = polyLines[i].Start;
                    minPoint_idx = i;
                    min_start_or_end = true;
                }

                if (minPoint.Y > polyLines[i].End.Y ||
                  (minPoint.Y == polyLines[i].End.Y && minPoint.X > polyLines[i].End.X))
                {
                    minPoint = polyLines[i].End;
                    minPoint_idx = i;
                    min_start_or_end = false;
                }
            }

            Point prev, next;
            if (min_start_or_end)
            {
                prev = polyLines[((minPoint_idx - 1) + num_of_lines) % num_of_lines].Start;
                next = polyLines[minPoint_idx].End;
            }
            else
            {
                prev = polyLines[minPoint_idx].Start;
                next = polyLines[(minPoint_idx + 1) % num_of_lines].End;
            }

            Line l = new Line(prev, minPoint);
            var expectedTurn = HelperMethods.CheckTurn(l, next);

            while (polyLines.Count > 3)
            {
                num_of_lines = polyLines.Count;
                bool ear_found = false;

                for (int i = 0; i < num_of_lines; ++i)
                {
                    int next_idx = (i + 1) % num_of_lines;
                    Point prev_point = polyLines[i].Start;
                    Point curr_point = polyLines[i].End;
                    Point next_point = polyLines[next_idx].End;

                    var turn = HelperMethods.CheckTurn(polyLines[i], next_point);
                    if (turn == expectedTurn && turn != Enums.TurnType.Colinear)
                    {
                        bool is_ear = true;
                        for (int j = 0; j < num_of_lines; ++j)
                        {
                            Point p = polyLines[j].Start;
                            if (prev_point.Equals(p) || curr_point.Equals(p) || next_point.Equals(p))
                            {
                                continue;
                            }

                            if (HelperMethods.PointInTriangle(p, prev_point, curr_point, next_point) != Enums.PointInPolygon.Outside)
                            {
                                is_ear = false;
                                break;
                            }
                        }

                        if (is_ear)
                        {
                            Line newDiagonal = new Line(prev_point, next_point);
                            outLines.Add(newDiagonal);

                            if (i == num_of_lines - 1)
                            {
                                polyLines.RemoveAt(i);
                                polyLines[0] = newDiagonal;
                            }
                            else
                            {
                                polyLines[i] = newDiagonal;
                                polyLines.RemoveAt(next_idx);
                            }

                            ear_found = true;
                            break;
                        }
                    }
                }

                if (!ear_found)
                {
                    break;
                }
            }
        }

        public override string ToString()
        {
            return "Subtracting Ears";
        }
    }
}
