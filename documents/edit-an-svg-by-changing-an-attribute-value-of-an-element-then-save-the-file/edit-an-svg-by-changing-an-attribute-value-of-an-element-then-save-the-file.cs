// Task: Edit an SVG by changing an attribute value of an element, then save the file.

using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Paths to the input SVG and the output SVG.
        string inputPath = "input.svg";
        string outputPath = "output.svg";

        // Load the existing SVG document.
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Access the root <svg> element.
            SVGSVGElement svgRoot = document.RootElement;

            // Find the rectangle with id="rect1".
            Element rectElement = svgRoot.QuerySelector("#rect1");
            if (rectElement == null)
            {
                Console.WriteLine("Element with id 'rect1' not found.");
                return;
            }

            // Change the fill attribute of the rectangle.
            rectElement.SetAttribute("fill", "#FF0000"); // red fill

            // Save the modified SVG document.
            document.Save(outputPath);
        }

        Console.WriteLine("Saved output.svg");
    }
}
