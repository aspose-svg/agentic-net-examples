// Task: Create an SVG document containing a visible rectangle with positive dimensions, apply scaling of 3
//       3, then save as large_scale.svg; attach the rectangle to the SVG root and save a local SVG file.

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

            // Namespace for SVG elements
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Create a visible rectangle with positive dimensions
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            rect.X.BaseVal.Value = 10;      // X position
            rect.Y.BaseVal.Value = 10;      // Y position
            rect.Width.BaseVal.Value = 100; // Width > 0
            rect.Height.BaseVal.Value = 50; // Height > 0
            rect.SetAttribute("fill", "orange"); // Make it visible

            // Apply scaling of 3 on both axes
            rect.SetAttribute("transform", "scale(3 3)");

            // Attach the rectangle to the SVG root
            svgRoot.AppendChild(rect);

            // Save the SVG document
            const string outputFile = "large_scale.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
