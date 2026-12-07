// Task: Define a pattern, apply it to a path element, and output the resulting SVG file.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the <svg> root element, define a pattern in <defs>,
            // create a path and apply the pattern as its fill
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400).Height(200)
                .ViewBox(0, 0, 400, 200)

                // Define reusable pattern
                .AddDefs(defs => defs
                    .AddPattern(p => p
                        .Id("dotsPattern")
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                        .Width(20).Height(20)
                        // Small circle motif inside the tile
                        .AddCircle(c => c
                            .Cx(10).Cy(10).R(4)
                            .Fill(Color.Navy))))
                
                // Add a rectangular path that uses the pattern fill
                .AddPath(p => p
                    .D(d => d
                        .M(50, 150)
                        .L(350, 150)
                        .L(350, 50)
                        .L(50, 50)
                        .Z())
                    .Fill(paint => paint.PaintServerId("dotsPattern"))
                    .Stroke(Color.Black))

                // Attach the built <svg> element to the document
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG file
            const string outputFile = "pattern-path.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
