// Task: Modify an existing SVGCircleElement using its builder, adjust its attributes, and rebuild the
//       document; attach the constructed elements and save a local SVG document.

using System;
using System.Linq;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load the existing SVG file (must exist in the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Find the first <circle> element in the document
            SVGCircleElement circle = document.GetElementsByTagName("circle")
                                               .FirstOrDefault() as SVGCircleElement;
            if (circle == null)
                throw new InvalidOperationException("No <circle> element found in the SVG document.");

            // Modify the circle using the fluent builder API
            new SVGCircleElementBuilder()
                .Cx(200)                     // new X‑center
                .Cy(150)                     // new Y‑center
                .R(80)                       // new radius
                .Fill(Color.LightBlue)       // fill colour
                .Stroke(Color.DarkBlue)      // stroke colour
                .StrokeWidth(5)              // stroke width
                .Build(circle);              // apply changes to the existing element

            // Save the modified document
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
