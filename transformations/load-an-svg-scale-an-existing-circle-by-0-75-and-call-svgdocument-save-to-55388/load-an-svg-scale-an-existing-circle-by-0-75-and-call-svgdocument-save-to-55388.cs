// Task: Load an SVG, scale an existing circle by 0.75, and call SVGDocument.Save to write a local SVG file.

using System;
using System.Linq;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the SVG file that contains a circle element.
        string inputPath = "input.svg";
        // Path for the modified SVG output.
        string outputPath = "scaled.svg";

        // Load the existing SVG document.
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Locate the first <circle> element in the document.
            SVGCircleElement circle = document.GetElementsByTagName("circle")
                                              .FirstOrDefault() as SVGCircleElement;
            if (circle == null)
                throw new InvalidOperationException("No <circle> element found in the SVG.");

            // Apply a uniform scaling of 0.75 to the circle via the transform attribute.
            circle.SetAttribute("transform", "scale(0.75)");

            // Save the modified SVG to a new file.
            document.Save(outputPath);
        }

        Console.WriteLine("Saved scaled.svg");
    }
}
