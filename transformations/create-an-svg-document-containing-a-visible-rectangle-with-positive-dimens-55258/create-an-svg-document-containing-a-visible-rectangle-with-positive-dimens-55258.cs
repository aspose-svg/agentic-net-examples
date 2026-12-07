// Task: Create an SVG document containing a visible rectangle with positive dimensions, set position and
//       size attributes, apply scale transformation via SetAttribute, then save; attach the rectangle to the
//       SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string outputFile = "output.svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element
            const string svgNs = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(svgNs, "rect");

            // Set position and size (positive dimensions)
            rect.X.BaseVal.Value = 20;      // x‑position
            rect.Y.BaseVal.Value = 30;      // y‑position
            rect.Width.BaseVal.Value = 150; // width
            rect.Height.BaseVal.Value = 100; // height

            // Optional visual styling
            rect.SetAttribute("fill", "orange");

            // Apply a scale transformation using SetAttribute
            rect.SetAttribute("transform", "scale(1.5)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
