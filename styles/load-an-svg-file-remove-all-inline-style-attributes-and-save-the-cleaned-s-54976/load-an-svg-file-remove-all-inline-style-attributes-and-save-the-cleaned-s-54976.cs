// Task: Load an SVG file, remove all inline style attributes, and save the cleaned SVG document.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputPath = "input.svg";

        // Output file for the cleaned SVG
        const string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Select every element in the document
            var allElements = document.QuerySelectorAll("*");

            // Remove any inline style attribute present on an element
            foreach (Element element in allElements)
            {
                if (element.HasAttribute("style"))
                {
                    element.RemoveAttribute("style");
                }
            }

            // Save the cleaned SVG
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
