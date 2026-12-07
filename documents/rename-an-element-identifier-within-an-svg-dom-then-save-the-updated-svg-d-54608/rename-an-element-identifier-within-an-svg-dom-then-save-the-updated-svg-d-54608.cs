// Task: Rename an element identifier within an SVG DOM, then save the updated SVG document.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file containing the element to rename
        const string inputPath = "input.svg";
        // Output SVG file with the updated identifier
        const string outputPath = "output.svg";

        // Identifier to be renamed and its new value
        const string oldId = "rect1";
        const string newId = "rectRenamed";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Locate the element by its current id using a CSS selector
            Element element = document.QuerySelector("#" + oldId);
            if (element == null)
            {
                Console.WriteLine($"Element with id '{oldId}' not found.");
                return;
            }

            // Rename the element by setting a new 'id' attribute value
            element.SetAttribute("id", newId);

            // Save the modified SVG document
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
