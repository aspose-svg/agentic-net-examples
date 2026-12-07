// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply scale of 2 0.5
//       via SetAttribute, then save as scaled.svg; attach the rectangle to the SVG root and save a local SVG
//       file.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element with positive dimensions
            const string SvgNs = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNs, "rect");
            rect.X.BaseVal.Value = 10;      // X position
            rect.Y.BaseVal.Value = 10;      // Y position
            rect.Width.BaseVal.Value = 100; // Width > 0
            rect.Height.BaseVal.Value = 50; // Height > 0
            rect.SetAttribute("fill", "red"); // Make it visible

            // Apply non‑uniform scaling (scale X by 2, Y by 0.5) via SetAttribute
            rect.SetAttribute("transform", "scale(2,0.5)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG document
            string outputPath = "scaled.svg";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
