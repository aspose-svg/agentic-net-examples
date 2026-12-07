// Task: Modify an existing circle element's radius via its builder and save the updated SVG.

using System;
using System.Linq;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Path to the input SVG file (must exist in the working directory)
        const string inputPath = "input.svg";
        // Path for the modified SVG output
        const string outputPath = "output.svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Find the first <circle> element in the document
            SVGCircleElement circle = document.GetElementsByTagName("circle")
                                             .FirstOrDefault() as SVGCircleElement;

            if (circle == null)
                throw new InvalidOperationException("No <circle> element found in the SVG.");

            // Modify the radius of the existing circle using the builder
            new SVGCircleElementBuilder()
                .R(80)                     // New radius value (you can change this as needed)
                .Build(circle);            // Apply changes to the existing element

            // Save the updated SVG document
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
