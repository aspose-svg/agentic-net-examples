// Task: Load a local SVG, find path1 by ID and set its d to M 10 10 L 90 90, and save the updated SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load the SVG file from the current working directory.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Find the <path> element with id="path1".
            // The CSS selector "#path1" selects an element by its ID.
            SVGPathElement pathElement = document.QuerySelector("#path1") as SVGPathElement;

            if (pathElement == null)
            {
                Console.WriteLine("Path element with id 'path1' not found.");
                return;
            }

            // Update the 'd' attribute to the new path data.
            pathElement.SetAttribute("d", "M 10 10 L 90 90");

            // Save the modified SVG back to a new file.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
