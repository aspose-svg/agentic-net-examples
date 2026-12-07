// Task: Load SVG, add a background rectangle with a solid color, then save the SVG.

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

            // Create a <rect> element that will serve as the background
            SVGRectElement backgroundRect = (SVGRectElement)document.CreateElementNS(
                "http://www.w3.org/2000/svg", "rect");

            // Make the rectangle cover the whole canvas and set a solid fill color
            backgroundRect.SetAttribute("width", "100%");
            backgroundRect.SetAttribute("height", "100%");
            backgroundRect.SetAttribute("fill", "#ffcc00"); // solid background color

            // Insert the rectangle as the first child so it appears behind other content
            svgElement.InsertBefore(backgroundRect, svgElement.FirstChild);

            // Save the modified SVG
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
