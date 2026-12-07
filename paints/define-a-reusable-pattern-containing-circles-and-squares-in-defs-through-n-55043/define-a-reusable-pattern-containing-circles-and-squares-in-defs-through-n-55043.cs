// Task: Define a reusable pattern containing circles and squares in defs through nested builder calls, apply
//       its PaintServerId to an ellipse fill, and save SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the SVG structure with a reusable pattern and an ellipse that uses it
            new SVGSVGElementBuilder()
                .Width(500).Height(400)                     // Canvas size
                .ViewBox(0, 0, 500, 400)                    // ViewBox
                // Define the pattern in <defs>
                .AddDefs(d => d
                    .AddPattern(p => p
                        .Id("myPattern")                    // Pattern identifier
                        .Rect(0, 0, 20, 20)                // Pattern rectangle
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                        // Circle inside the pattern
                        .AddCircle(c => c
                            .Cx(5).Cy(5).R(5)
                            .Fill(Color.Red))
                        // Square (rect) inside the pattern
                        .AddRect(r => r
                            .Rect(10, 10, 5, 5)
                            .Fill(Color.Blue))))
                // Ellipse that uses the pattern as its fill
                .AddEllipse(e => e
                    .Cx(250).Cy(200).Rx(100).Ry(50)
                    .Fill(pt => pt.PaintServerId("myPattern")))
                // Build the SVG element into the document's root
                .Build(document.RootElement);

            // Save the SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
