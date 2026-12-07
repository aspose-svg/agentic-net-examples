// Task: Create an SVG document containing a visible rectangle with positive dimensions, set stroke
//       dasharray, apply skewX via SetAttribute on the rectangle's transform attribute, then save; attach
//       the rectangle to the SVG root and save a local SVG file.

// Program.cs
// Creates an SVG file with a rectangle that has a stroke dasharray and a skewX transform.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Get the root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // Create a <rect> element in the SVG namespace.
            const string SvgNamespace = "http://www.w3.org/2000/svg";
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");

            // Set geometry (positive dimensions) and visual attributes.
            rect.X.BaseVal.Value = 10;      // x position
            rect.Y.BaseVal.Value = 20;      // y position
            rect.Width.BaseVal.Value = 100; // width > 0
            rect.Height.BaseVal.Value = 50; // height > 0
            rect.SetAttribute("fill", "lightgreen");
            rect.SetAttribute("stroke", "black");
            rect.SetAttribute("stroke-width", "2");

            // Set stroke dash pattern.
            rect.SetAttribute("stroke-dasharray", "8,4");

            // Apply a skewX transformation via SetAttribute on the 'transform' attribute.
            rect.SetAttribute("transform", "skewX(30)");

            // Attach the rectangle to the SVG root.
            svgRoot.AppendChild(rect);

            // Save the SVG document to a local file.
            const string outputFile = "output.svg";
            document.Save(outputFile);

            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
