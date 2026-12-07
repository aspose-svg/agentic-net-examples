// Task: Load SVG, set fill-opacity on a shape to make its fill partially transparent, then save.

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
            // Find a shape to modify – here we use the rectangle with id="rect1"
            Element shape = document.QuerySelector("#rect1");
            if (shape == null)
            {
                Console.WriteLine("Shape with id 'rect1' not found.");
                return;
            }

            // Apply partial transparency to the fill
            shape.SetAttribute("fill-opacity", "0.4");

            // Save the updated SVG
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
