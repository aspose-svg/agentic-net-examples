// Task: Load a local SVG, apply scale(1.2) to an existing circle, and save the transformed SVG.

using System;
using System.Linq;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string inputFile = "shapes.svg";
        const string outputFile = "scaled-circle.svg";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Find the first <circle> element
            SVGCircleElement circle = document.GetElementsByTagName("circle")
                                             .FirstOrDefault() as SVGCircleElement;
            if (circle == null)
                throw new InvalidOperationException("No <circle> element found in the SVG.");

            // Current centre of the circle
            float cx = circle.Cx.BaseVal.Value;
            float cy = circle.Cy.BaseVal.Value;

            // Desired uniform scale factor
            const float scaleFactor = 1.2f;

            // Translate so that scaling occurs about the circle's centre
            float dx = cx * (1 - scaleFactor);
            float dy = cy * (1 - scaleFactor);

            // Apply the combined translate‑scale transform
            circle.SetAttribute("transform", $"translate({dx},{dy}) scale({scaleFactor})");

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
