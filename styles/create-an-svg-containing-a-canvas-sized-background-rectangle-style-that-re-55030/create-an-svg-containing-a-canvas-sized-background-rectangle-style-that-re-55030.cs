// Task: Create an SVG containing a canvas-sized background rectangle, style that rectangle with a CSS fill
//       rule, and save SVG.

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
            SVGSVGElement svg = document.RootElement;

            // Create a rectangle that covers the entire canvas
            SVGRectElement rect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Position at the origin
            rect.X.BaseVal.Value = 0;
            rect.Y.BaseVal.Value = 0;

            // Use percentages so the rectangle matches the canvas size
            rect.SetAttribute("width", "100%");
            rect.SetAttribute("height", "100%");

            // Apply a fill colour via a CSS rule
            rect.Style.SetProperty("fill", "#ebf3f6");

            // Insert the rectangle as the first child (background layer)
            svg.InsertBefore(rect, svg.FirstChild);

            // Save the SVG document
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
