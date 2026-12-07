// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply vertical flip
//       matrix "1 0 0 -1 0 0" via SetAttribute on the rectangle's transform attribute, then save; attach the
//       rectangle to the SVG root and save a local SVG file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element with positive dimensions
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 50;      // X position
            rect.Y.BaseVal.Value = -100;    // Y position (negative so the flip brings it into view)
            rect.Width.BaseVal.Value = 100; // Width > 0
            rect.Height.BaseVal.Value = 50; // Height > 0
            rect.SetAttribute("fill", "orange"); // Fill color (different from default)

            // Apply a vertical flip matrix via SetAttribute
            rect.SetAttribute("transform", "matrix(1 0 0 -1 0 0)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG file
            string outputPath = "flipped-rect.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
