// Task: Load a local SVG file, select an element with QuerySelector, change its fill attribute, and save.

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
            // Get the root <svg> element
            SVGSVGElement root = document.RootElement;

            // Select an element (e.g., the rectangle with id="rect1")
            Element element = root.QuerySelector("#rect1");
            if (element == null)
            {
                Console.WriteLine("Target element not found.");
                return;
            }

            // Change its fill attribute
            element.SetAttribute("fill", "green");

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
