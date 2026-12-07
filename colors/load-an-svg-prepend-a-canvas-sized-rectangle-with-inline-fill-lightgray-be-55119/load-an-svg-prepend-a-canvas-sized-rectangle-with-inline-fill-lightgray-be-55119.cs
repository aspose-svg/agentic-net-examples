// Task: Load an SVG, prepend a canvas-sized rectangle with inline fill lightgray behind existing content,
//       and save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (relative to the working directory)
        const string inputFile = "input.svg";
        // Path for the resulting SVG file
        const string outputFile = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element
            SVGSVGElement svgElement = document.RootElement;

            // SVG namespace URI
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Create a rectangle that covers the whole canvas
            SVGRectElement rectElement = (SVGRectElement)document.CreateElementNS(SvgNamespace, "rect");
            // Set size to 100% of the viewport and fill it with light gray
            rectElement.SetAttribute("width", "100%");
            rectElement.SetAttribute("height", "100%");
            rectElement.SetAttribute("fill", "lightgray");

            // Insert the rectangle as the first child so it appears behind existing content
            svgElement.InsertBefore(rectElement, svgElement.FirstChild);

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
