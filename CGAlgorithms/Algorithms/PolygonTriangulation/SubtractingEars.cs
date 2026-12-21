using CGUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CGAlgorithms.Algorithms.PolygonTriangulation
{
    class SubtractingEars : Algorithm
    {
        private class Vertex
        {
            public Point Position;
            public bool IsReflex = false; // redundant, not important as we check convexity using a function
            public bool IsEar = false;
            
        }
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
            // start of the core algorithm
            LinkedList<Vertex> the_polygon = new LinkedList<Vertex>();
            foreach(var line in polyLines)
            {
                the_polygon.AddLast(new Vertex { Position = line.Start });
            }

            // 1. Classify Reflex vertices
            var currNode = the_polygon.First;
            HashSet<LinkedListNode<Vertex>> reflexNodes = new HashSet<LinkedListNode<Vertex>>();
            while (currNode != null) // O(N)
            {
                // Check if currNode is NOT convex -> add currNode to reflexNodes
                if (!IsConvex(currNode, the_polygon, expectedTurn))
                    reflexNodes.Add(currNode);

                currNode = currNode.Next;
            }

            // 2. Classify initial Ears
            currNode = the_polygon.First;
            HashSet<LinkedListNode<Vertex>> earNodes = new HashSet<LinkedListNode<Vertex>>();
            while (currNode != null) // O(N^2) total
            {
                // Check if currNode is an ear -> add currNode to earNodes 
                if (IsEar(currNode, the_polygon, reflexNodes, expectedTurn)) // O(N), as we check all reflex vertices only
                    earNodes.Add(currNode);
                currNode = currNode.Next;
            }

            while (the_polygon.Count > 3 && earNodes.Count > 0) // O(N^2)
            {
                // 1. Pop one ear node from earNodes
                LinkedListNode<Vertex> earNode = earNodes.First();
                earNodes.Remove(earNode);

                // 2. Get its prev and next neighbors in polygon before removing it
                var prev_vertex = GetPrev(earNode, the_polygon);
                var next_vertex = GetNext(earNode, the_polygon);

                // 3. Add the new diagonal (prev -> next) to outLines
                outLines.Add(new Line(prev_vertex.Value.Position, next_vertex.Value.Position));

                // 4. Remove curr from polygon
                the_polygon.Remove(earNode);

                // 5. Update prev and next vertices using UpdateVertex
                UpdateVertex(prev_vertex, the_polygon, reflexNodes, earNodes, expectedTurn);
                UpdateVertex(next_vertex, the_polygon, reflexNodes, earNodes, expectedTurn);
            }
            int counts = outLines.Count;
            Console.WriteLine($"Number of diagonals: {counts}");
            

        }

        private LinkedListNode<Vertex> GetPrev(LinkedListNode<Vertex> node, LinkedList<Vertex> polygon)
        {
            if (node.Previous == null)
                return polygon.Last;
            else
                return node.Previous;
        }

        private LinkedListNode<Vertex> GetNext(LinkedListNode<Vertex> node, LinkedList<Vertex> polygon)
        {
            if (node.Next == null)
                return polygon.First;
            else
                return node.Next;
        }

        private bool IsConvex(LinkedListNode<Vertex> node, LinkedList<Vertex> polygon, Enums.TurnType expectedTurn)
        {
            var prev = GetPrev(node, polygon).Value.Position;
            var next = GetNext(node, polygon).Value.Position;
            var curr = node.Value.Position;
            var turn = HelperMethods.CheckTurn(new Line(prev, curr), next);
            if (turn == expectedTurn && turn != Enums.TurnType.Colinear)
            {
                node.Value.IsReflex = false;
                return true;
            }
            else
            {
                node.Value.IsReflex = true;
                return false;
            }
        }

        private bool IsEar(LinkedListNode<Vertex> node, LinkedList<Vertex> polygon, HashSet<LinkedListNode<Vertex>> reflexNodes, Enums.TurnType expectedTurn)
        {
            if (!IsConvex(node, polygon, expectedTurn))
            {
                node.Value.IsEar = false;
                return false;
            }
            else
            {
                var prev = GetPrev(node, polygon).Value.Position;
                var next = GetNext(node, polygon).Value.Position;
                var curr = node.Value.Position;

                foreach (var r_node in reflexNodes)
                {
                    var r_point = r_node.Value.Position;
                    if(r_point.Equals(curr) || r_point.Equals(prev) || r_point.Equals(next))
                    {
                        continue;
                    }
                    
                    if(HelperMethods.PointInTriangle(r_point, prev, curr, next) != Enums.PointInPolygon.Outside)
                    {
                        node.Value.IsEar = false;
                        return false;
                    }
                }
                node.Value.IsEar = true;
                return true;

            }
        }
        private void UpdateVertex(LinkedListNode<Vertex> node, LinkedList<Vertex> polygon, HashSet<LinkedListNode<Vertex>> reflexNodes, HashSet<LinkedListNode<Vertex>> earNodes, Enums.TurnType expectedTurn)
        {
            if (polygon.Count <= 3 || node.List == null)
                return;

            var prev = GetPrev(node, polygon);
            var next = GetNext(node, polygon);
            var turn = HelperMethods.CheckTurn(new Line(prev.Value.Position, node.Value.Position), next.Value.Position);

            if (turn == Enums.TurnType.Colinear)
            {
                reflexNodes.Remove(node);
                earNodes.Remove(node);
                polygon.Remove(node);

                UpdateVertex(prev, polygon, reflexNodes, earNodes, expectedTurn);
                UpdateVertex(next, polygon, reflexNodes, earNodes, expectedTurn);
                return;
            }

            bool isConvex = (turn == expectedTurn);
            node.Value.IsReflex = !isConvex;

            if (!isConvex)
            {
                reflexNodes.Add(node);
                earNodes.Remove(node);
                node.Value.IsEar = false;
                return;
            }

            reflexNodes.Remove(node);

            if (IsEar(node, polygon, reflexNodes, expectedTurn))
            {
                earNodes.Add(node);
            }
            else
            {
                earNodes.Remove(node);
            }
        }

        /**     private void UpdateVertex(LinkedListNode<Vertex> node, LinkedList<Vertex> polygon, HashSet<LinkedListNode<Vertex>> reflexNodes, HashSet<LinkedListNode<Vertex>> earNodes, Enums.TurnType expectedTurn)
             {
                 if (reflexNodes.Contains(node))
                 {
                     if (IsConvex(node, polygon, expectedTurn))
                     {
                         reflexNodes.Remove(node);
                     }
                 }
                 // we can write "else return;" as it is reflex so no need for checking if is it ear

                
                 if (IsEar(node, polygon, reflexNodes, expectedTurn))
                 {
                     earNodes.Add(node);
                 }
                 else
                 {
                     earNodes.Remove(node);
                 }
             } **/

        public override string ToString()
        {
            return "Subtracting Ears";
        }
    }
}
