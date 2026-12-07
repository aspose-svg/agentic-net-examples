// Task: Add a pattern with PaintBuilder, reference it via PaintServerId for fill and stroke of a shape, then
//       save.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element.
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400)                // Canvas width
                .Height(300)               // Canvas height
                .ViewBox(0, 0, 400, 300)   // ViewBox for scaling
                .AddG(g => g
                    // Define a reusable pattern with id "dots".
                    .AddPattern(p => p
                        .Id("dots")
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                        .Width(20).Height(20)
                        // Motif: a small navy circle centered in the tile.
                        .AddCircle(c => c
                            .Cx(10).Cy(10).R(5)
                            .Fill(Color.Navy)))
                    // Add a rectangle that uses the pattern for both fill and stroke.
                    .AddRect(r => r
                        .Rect(50, 50, 300, 150)
                        .Fill(pb => pb.PaintServerId("dots"))
                        .Stroke(pb => pb.PaintServerId("dots"))
                        .StrokeWidth(2)))
                // Build the <svg> element into the document.
                .Build(document.FirstChild as SVGSVGElement);

            // Save the SVG file.
            const string outputFile = "pattern-shape.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
