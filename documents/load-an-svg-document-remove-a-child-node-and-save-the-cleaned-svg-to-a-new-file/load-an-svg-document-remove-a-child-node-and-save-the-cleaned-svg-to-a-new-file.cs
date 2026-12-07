// Task: Load an SVG document, remove a child node, and save the cleaned SVG to a new file.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputPath = "input.svg";
        const string outputPath = "cleaned.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Locate the element to remove (example: element with id="rect1")
            Element elementToRemove = document.QuerySelector("#rect1");

            // If the element exists, remove it from the DOM
            if (elementToRemove != null)
            {
                elementToRemove.Remove();
            }

            // Save the modified SVG to a new file
            document.Save(outputPath);
        }

        // Inform the user about the result
        Console.WriteLine("Saved cleaned.svg");
    }
}
