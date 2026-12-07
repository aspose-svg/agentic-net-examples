// Task: Load an existing SVG file, modify an attribute in the SVGDocument, and save the edited SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG file (present in the working directory)
        string inputPath = "input.svg";
        // Output SVG file
        string outputPath = "output.svg";

        // Load the SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Try to find the first <rect> element in the document
            Element rect = document.QuerySelector("rect");

            if (rect != null)
            {
                // Change its fill attribute to red
                rect.SetAttribute("fill", "#FF0000");
            }
            else
            {
                // If no <rect> is found, modify the root <svg> width attribute as a fallback
                document.RootElement.SetAttribute("width", "500");
            }

            // Save the edited SVG
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
