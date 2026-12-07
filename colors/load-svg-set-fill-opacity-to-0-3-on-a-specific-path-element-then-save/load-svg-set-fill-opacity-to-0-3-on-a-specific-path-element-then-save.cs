// Task: Load SVG, set fill-opacity to 0.3 on a specific path element, then save.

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

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Find the <path> element with the desired id (e.g., "path1")
            Element pathElement = document.QuerySelector("#path1");
            if (pathElement == null)
            {
                Console.WriteLine("Path element with id 'path1' not found.");
                return;
            }

            // Set fill opacity to 0.3
            pathElement.SetAttribute("fill-opacity", "0.3");

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
