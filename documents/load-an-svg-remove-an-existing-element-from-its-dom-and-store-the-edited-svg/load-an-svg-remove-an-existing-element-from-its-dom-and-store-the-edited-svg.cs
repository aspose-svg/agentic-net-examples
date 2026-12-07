// Task: Load an SVG, remove an existing element from its DOM, and store the edited SVG.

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
            // Find the first <rect> element in the document
            Element rectElement = document.QuerySelector("rect");

            if (rectElement == null)
            {
                Console.WriteLine("No <rect> element found to remove.");
                return;
            }

            // Remove the found element from its parent node
            rectElement.ParentNode.RemoveChild(rectElement);

            // Save the edited SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
