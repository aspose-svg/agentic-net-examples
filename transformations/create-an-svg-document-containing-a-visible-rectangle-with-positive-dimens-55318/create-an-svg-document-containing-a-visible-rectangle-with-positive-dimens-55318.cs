// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply 90 degree
//       rotation matrix "0 1 -1 0 0 0" via SetAttribute on the rectangle's transform attribute, then save;
//       attach the rectangle to the SVG root and save a local SVG file.

// Program.cs
// Creates an SVG with a rectangle, applies a 90° rotation matrix via SetAttribute, and saves it.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element.
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Position the rectangle so that after a 90° rotation about the origin it remains visible.
            rect.X.BaseVal.Value = 0;      // left edge at the origin
            rect.Y.BaseVal.Value = -100;   // placed above the origin
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 100;

            // Give the rectangle a fill colour.
            rect.SetAttribute("fill", "red");

            // Apply the exact matrix "0 1 -1 0 0 0" via the transform attribute.
            rect.SetAttribute("transform", "matrix(0,1,-1,0,0,0)");

            // Attach the rectangle to the SVG root.
            svgRoot.AppendChild(rect);

            // Save the SVG file.
            const string outputPath = "output.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
