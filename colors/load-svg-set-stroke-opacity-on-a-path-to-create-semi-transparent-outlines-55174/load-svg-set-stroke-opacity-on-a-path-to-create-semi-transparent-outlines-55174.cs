// Task: Load SVG, set stroke-opacity on a path to create semi‑transparent outlines, then save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Select the <path> element by its id (e.g., "path1")
            Element path = document.QuerySelector("#path1");
            if (path == null)
            {
                Console.WriteLine("Path element with id 'path1' not found.");
                return;
            }

            // Apply semi‑transparent stroke by setting stroke-opacity
            path.SetAttribute("stroke-opacity", "0.5");

            // Save the modified SVG back to a file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
