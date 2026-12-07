// Task: Load SVG, apply an RGBA transparent fill to a rectangle element, then save the modified SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load the SVG file from the current working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Find the first <rect> element in the document
            SVGRectElement rect = document.RootElement.QuerySelector("rect") as SVGRectElement;
            if (rect == null)
                throw new InvalidOperationException("No <rect> element found in the SVG.");

            // Apply a transparent RGBA fill color to the rectangle
            rect.SetAttribute("fill", "rgba(0, 119, 230, 0.35)");

            // Save the modified SVG to a new file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
