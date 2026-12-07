// Task: Load a local SVG file, update its width and height attributes, and save.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        string inputPath = "input.svg";
        // Output SVG file
        string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Access the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Update width and height attributes
            root.SetAttribute("width", "500");
            root.SetAttribute("height", "400");

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
