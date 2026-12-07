// Task: Load an existing SVG file into SVGDocument, modify a node attribute, and save the edited SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file (must exist in the working directory)
        const string inputPath = "input.svg";
        // Output file name for the edited SVG
        const string outputPath = "output.svg";

        // Load the SVG document from the file
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Locate the element with id="rect1" using a CSS selector
            Element element = document.QuerySelector("#rect1");
            if (element == null)
            {
                Console.WriteLine("Element with id 'rect1' not found.");
                return;
            }

            // Change (or add) the fill attribute to a solid red colour
            element.SetAttribute("fill", "#FF0000");

            // Save the modified SVG back to disk
            document.Save(outputPath);
        }

        // Inform the user that the file was saved
        Console.WriteLine("Saved output.svg");
    }
}
