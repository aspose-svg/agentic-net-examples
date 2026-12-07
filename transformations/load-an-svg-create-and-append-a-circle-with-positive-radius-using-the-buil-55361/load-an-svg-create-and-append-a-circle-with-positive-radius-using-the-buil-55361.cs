// Task: Load an SVG, create and append a circle with positive radius using the Builder API, apply
//       scale(1.5), and save SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (input.svg must exist in the working directory)
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Create a <circle> element with a positive radius and apply a scale(1.5) transform
            SVGCircleElement circle = new SVGCircleElementBuilder()
                .Cx(150)               // center X
                .Cy(150)               // center Y
                .R(30)                 // radius (positive)
                .Transform(t => t.Scale(1.5f, 1.5f)) // apply uniform scaling
                .Build(document);      // build the element within the document

            // Append the new circle to the root <svg> element
            document.RootElement.AppendChild(circle);

            // Save the modified SVG
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
