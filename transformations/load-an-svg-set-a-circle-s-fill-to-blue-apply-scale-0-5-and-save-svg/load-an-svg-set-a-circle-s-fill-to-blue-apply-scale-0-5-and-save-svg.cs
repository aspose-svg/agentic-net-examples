// Task: Load an SVG, set a circle's fill to blue, apply scale(0.5), and save SVG.

using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Path to the input SVG file (present in the working directory)
        const string inputPath = "input.svg";
        // Path for the edited SVG output
        const string outputPath = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Get the root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Find the first <circle> element in the document
            SVGCircleElement circle = svgRoot.QuerySelector("circle") as SVGCircleElement;
            if (circle == null)
                throw new InvalidOperationException("No <circle> element found in the SVG.");

            // Change the fill color to blue
            circle.SetAttribute("fill", "blue");

            // Apply a uniform scale of 0.5 using the transform attribute
            circle.SetAttribute("transform", "scale(0.5)");

            // Save the modified SVG
            document.Save(outputPath);
        }

        Console.WriteLine("Saved " + outputPath);
    }
}
