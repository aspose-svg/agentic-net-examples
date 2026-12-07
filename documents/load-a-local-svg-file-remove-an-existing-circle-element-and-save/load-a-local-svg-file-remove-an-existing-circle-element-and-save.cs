// Task: Load a local SVG file, remove an existing <circle> element, and save.

using System;
using System.Linq;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Paths to the input SVG and the output SVG.
        const string inputPath = "input.svg";
        const string outputPath = "output.svg";

        // Load the SVG document from the local file.
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Find the first <circle> element in the document.
            SVGCircleElement circle = document.GetElementsByTagName("circle")
                                             .FirstOrDefault() as SVGCircleElement;

            // If a circle was found, remove it from the DOM.
            if (circle != null)
            {
                circle.Remove();
            }

            // Save the modified SVG to a new file.
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
