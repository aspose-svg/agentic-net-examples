// Task: Load an SVG file, apply presentation attributes to <text> elements only, and save the SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Path to the source SVG file (must exist in the working directory)
        const string inputFile = "input.svg";
        // Path for the modified SVG output
        const string outputFile = "output.svg";

        // Load the SVG document from the file system
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Select all <text> elements in the document
            NodeList textElements = document.QuerySelectorAll("text");

            // Apply presentation attributes to each <text> element
            foreach (Element textElement in textElements)
            {
                // Example presentation attributes – adjust as needed
                textElement.SetAttribute("fill", "red");
                textElement.SetAttribute("font-size", "24px");
            }

            // Save the modified SVG back to a file
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
