// Task: Create an SVG document containing a visible rectangle with positive dimensions, set transform
//       attribute with translate, rotate, and scale functions via SetAttribute, then save; attach the
//       rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Set geometry (positive dimensions)
            rect.X.BaseVal.Value = 20;      // x position
            rect.Y.BaseVal.Value = 20;      // y position
            rect.Width.BaseVal.Value = 100; // width
            rect.Height.BaseVal.Value = 50; // height

            // Set a visible fill colour
            rect.SetAttribute("fill", "orange");

            // Apply a combined transform: translate, rotate (about centre), and scale
            // The values keep the rectangle inside the default canvas.
            string transformValue = "translate(50,30) rotate(30,70,45) scale(1.2,1.2)";
            rect.SetAttribute("transform", transformValue);

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file locally
            string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
