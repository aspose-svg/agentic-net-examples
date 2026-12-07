// Task: Load an SVG, set root width and height to positive dimensions, scale an existing circle by 1.2, and
//       save SVG.

using System;
using System.Linq;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Access the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Ensure the root has positive width and height attributes
            svgRoot.SetAttribute("width", "400");
            svgRoot.SetAttribute("height", "300");

            // Find the first <circle> element in the document
            SVGCircleElement circle = document.GetElementsByTagName("circle")
                                              .FirstOrDefault() as SVGCircleElement;

            if (circle != null)
            {
                // Apply a uniform scale of 1.2 to the circle via the transform attribute
                circle.SetAttribute("transform", "scale(1.2)");
            }

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
