// Task: Create an SVG document containing a visible rectangle with positive dimensions, combine scale,
//       skewX, and rotate using the rectangle's transform attribute, then save; attach the rectangle to the
//       SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element in the SVG namespace
            const string SvgNs = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNs, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;   // x‑coordinate
            rect.Y.BaseVal.Value = 20;   // y‑coordinate
            rect.Width.BaseVal.Value = 100;
            rect.Height.BaseVal.Value = 60;

            // Give the rectangle a visible fill colour
            rect.SetAttribute("fill", "green");

            // Combine scale, skewX and rotate in a single transform attribute
            //   scale(1.5)   – enlarge 150 %
            //   skewX(30)    – skew 30 degrees along the X axis
            //   rotate(45,70,70) – rotate 45° around point (70,70)
            rect.SetAttribute("transform", "scale(1.5) skewX(30) rotate(45,70,70)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file in the current working directory
            const string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
