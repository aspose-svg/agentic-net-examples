// Task: Load a local SVG, set the root viewBox to 0 0 400 300, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input SVG file that does NOT already have the required viewBox.
        const string inputFile = "shapes.svg";
        // Output file with the updated viewBox.
        const string outputFile = "output.svg";

        // Load the SVG document from the local file.
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Get the root <svg> element.
            SVGSVGElement root = document.RootElement;

            // Set the viewBox attribute to "0 0 400 300".
            root.SetAttribute("viewBox", "0 0 400 300");

            // Save the modified SVG.
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
