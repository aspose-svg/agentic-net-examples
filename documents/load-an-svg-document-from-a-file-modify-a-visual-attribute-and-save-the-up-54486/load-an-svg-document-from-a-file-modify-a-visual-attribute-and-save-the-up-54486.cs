// Task: Load an SVG document from a file, modify a visual attribute, and save the updated SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the SVG document from the file
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Access the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Find the first <rect> element (or a specific one by id) to modify
            Element rect = root.QuerySelector("rect#rect1") ?? root.QuerySelector("rect");

            // If a rectangle is found, change its fill color
            if (rect != null)
            {
                rect.SetAttribute("fill", "#FF0000"); // set fill to red
            }

            // Save the modified SVG document
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
