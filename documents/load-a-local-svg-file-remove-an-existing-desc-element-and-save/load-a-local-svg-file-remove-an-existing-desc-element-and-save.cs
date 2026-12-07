// Task: Load a local SVG file, remove an existing <desc> element, and save.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputFile = "input.svg";

        // Output SVG file
        const string outputFile = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Find the first <desc> element in the document
            Element descElement = document.QuerySelector("desc");

            // If a <desc> element is found, remove it from its parent node
            if (descElement != null && descElement.ParentNode != null)
            {
                descElement.ParentNode.RemoveChild(descElement);
            }

            // Save the modified SVG document
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
