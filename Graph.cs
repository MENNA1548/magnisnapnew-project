using MagniSnap;
using System;
using System.Collections.Generic;
using System.IO;

namespace intelligent_scissors
{
    internal class Graph
    {
        private Node[,] nodes;
        private RGBPixel[,] imageMatrix;
        private int width;
        private int height;

        public Graph(RGBPixel[,] matrix)
        {
            imageMatrix = matrix;
            height = ImageToolkit.GetHeight(matrix);
            width = ImageToolkit.GetWidth(matrix);

            nodes = new Node[height, width];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    nodes[y, x] = new Node(x, y);
                }
            }
        }


        private double CalculateWeight(int x1, int y1, int x2, int y2)
        {
            double energy = 1.0;

            if (x2 > x1)
                energy = ImageToolkit.CalculatePixelEnergies(x1, y1, imageMatrix).X;
            else if (y2 > y1)
                energy = ImageToolkit.CalculatePixelEnergies(x1, y1, imageMatrix).Y;
            else if (x2 < x1)
                energy = ImageToolkit.CalculatePixelEnergies(x2, y2, imageMatrix).X;
            else if (y2 < y1)
                energy = ImageToolkit.CalculatePixelEnergies(x2, y2, imageMatrix).Y;

            return 1.0 / energy;
        }

        public void RunDijkstra(int startX, int startY)
        {

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    nodes[y, x].distance = double.MaxValue;
                    nodes[y, x].parent = null;
                    nodes[y, x].isVisited = false;
                }
            }

            PriorityQueue<Node> queue = new PriorityQueue<Node>();

            Node start = nodes[startY, startX];
            start.distance = 0;
            queue.Enqueue(start);

            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };

            while (queue.Count() > 0)
            {
                Node current = queue.Dequeue();
                if (current.isVisited) continue;
                current.isVisited = true;

                for (int i = 0; i < 4; i++)
                {
                    int nx = current.x + dx[i];
                    int ny = current.y + dy[i];

                    if (nx < 0 || ny < 0 || nx >= width || ny >= height)
                        continue;

                    Node neighbor = nodes[ny, nx];
                    if (neighbor.isVisited) continue;

                    double weight = CalculateWeight(current.x, current.y, nx, ny);
                    double newDist = current.distance + weight;

                    if (newDist < neighbor.distance)
                    {
                        neighbor.distance = newDist;
                        neighbor.parent = current;
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }

        public List<(int x, int y)> BacktrackPath(
            int startX, int startY,
            int endX, int endY)
        {
            List<(int x, int y)> path = new List<(int x, int y)>();
            Node current = nodes[endY, endX];

            while (current != null)
            {
                path.Add((current.x, current.y));
                if (current.x == startX && current.y == startY)
                    break;
                current = current.parent;
            }
            path.Reverse();
            return path;
        }
        public void SaveGraphToFile(string filename)
        {
            using (StreamWriter writer = new StreamWriter(filename))
            {
                writer.WriteLine("The graph that is constructed from the image");

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        int index = y * width + x;
                        writer.WriteLine($"The index node {index}");
                        writer.WriteLine("Edges");

                        // Check 4 neighbors and print edges
                        PrintEdge(writer, x, y, x + 1, y); // Right
                        PrintEdge(writer, x, y, x - 1, y); // Left
                        PrintEdge(writer, x, y, x, y + 1); // Down
                        PrintEdge(writer, x, y, x, y - 1); // Up
                    }
                }
            }
        }

        private void PrintEdge(StreamWriter w, int x1, int y1, int x2, int y2)
        {
            if (x2 < 0 || x2 >= width || y2 < 0 || y2 >= height) return;

            int index1 = y1 * width + x1;
            int index2 = y2 * width + x2;
            double weight = CalculateWeight(x1, y1, x2, y2);

            // Format 1E+16 for large numbers, otherwise normal decimal
            string weightStr = (weight >= 1e15) ? "1E+16" : weight.ToString("0.###############");

            w.WriteLine($"edge from   {index1}  To  {index2}  With Weights  {weightStr}");
        }
    }
}
