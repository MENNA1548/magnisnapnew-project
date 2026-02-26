using MagniSnap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace intelligent_scissors
{
    internal class PathDrawer
    {
        public static void DrawPath(RGBPixel[,] image, List<(int x, int y)> path, RGBPixel color)
        {
            // Loop over every pixel in the path
            foreach (var (x, y) in path)
            {
                // Make sure we are inside the image boundaries
                if (x >= 0 && x < image.GetLength(1) && y >= 0 && y < image.GetLength(0))
                {
                    image[y, x] = color;  // Set the pixel to the chosen color
                }
            }
        }
    }

}
