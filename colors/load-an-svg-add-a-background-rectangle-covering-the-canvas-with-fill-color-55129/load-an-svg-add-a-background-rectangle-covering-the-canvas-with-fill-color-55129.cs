// Task: Load an SVG, add a background rectangle covering the canvas with fill color RGBA 255,255,255,0.5,
//       then save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load the existing SVG file
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Get the root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // Create a rectangle that covers the entire canvas
            SVGRectElement backgroundRect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");
            backgroundRect.X.BaseVal.Value = 0;
            backgroundRect.Y.BaseVal.Value = 0;
            backgroundRect.SetAttribute("width", "100%");
            backgroundRect.SetAttribute("height", "100%");
            backgroundRect.SetAttribute("fill", "rgba(255,255,255,0.5)");

            // Insert the rectangle as the first child so it appears behind other content
            svgElement.InsertBefore(backgroundRect, svgElement.FirstChild);

            // Save the modified SVG
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
