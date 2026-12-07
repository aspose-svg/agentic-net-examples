// Task: Load an SVG file, remove inline style attributes when necessary, and save the cleaned SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        const string inputFile = "input.svg";
        // Output SVG file with inline styles removed
        const string outputFile = "cleaned.svg";

        // Load the SVG document from the file
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Select all elements in the document
            NodeList allElements = document.DocumentElement.QuerySelectorAll("*");

            // Iterate over each element and remove its inline style attribute if present
            foreach (Element element in allElements)
            {
                if (element.HasAttribute("style"))
                {
                    element.RemoveAttribute("style");
                }
            }

            // Save the cleaned SVG document
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
