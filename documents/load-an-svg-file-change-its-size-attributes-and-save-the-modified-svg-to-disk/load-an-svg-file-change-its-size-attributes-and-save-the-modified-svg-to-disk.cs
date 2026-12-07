// Task: Load an SVG file, change its size attributes, and save the modified SVG to disk.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputFile = "input.svg";
        // Output SVG file
        const string outputFile = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Access the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Change size attributes (width and height)
            root.SetAttribute("width", "500");   // new width
            root.SetAttribute("height", "400");  // new height

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
