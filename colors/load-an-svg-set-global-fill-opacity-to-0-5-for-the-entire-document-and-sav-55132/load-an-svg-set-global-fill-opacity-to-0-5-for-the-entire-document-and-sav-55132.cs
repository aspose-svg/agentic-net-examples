// Task: Load an SVG, set global fill-opacity to 0.5 for the entire document and save the result.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        string inputPath = "input.svg";
        string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Apply a global fill-opacity to the root <svg> element
            document.RootElement.SetAttribute("fill-opacity", "0.5");

            // Save the modified SVG
            document.Save(outputPath);
        }

        // Inform the user about the result
        Console.WriteLine($"Saved {outputPath}");
    }
}
