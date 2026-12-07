// Task: Combine a pattern fill on one shape and a linear gradient on another within a single SVG; save the
//       resulting artifact to a local file.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document and build its content.
        using (SVGDocument document = new SVGDocument())
        {
            // Build the <svg> element with size, defs (pattern + gradient) and two shapes.
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400).Height(200).ViewBox(0, 0, 400, 200)

                // Define reusable paint servers.
                .AddDefs(defs => defs
                    // Pattern definition (a navy dot on a transparent tile).
                    .AddPattern(p => p
                        .Id("myPattern")
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                        .Width(20).Height(20)
                        .AddCircle(c => c
                            .Cx(10).Cy(10).R(4)
                            .Fill(Color.Navy)))

                    // Linear gradient definition (red → blue).
                    .AddLinearGradient(g => g
                        .Id("myGradient")
                        .X1(0, LengthType.Percentage).Y1(0, LengthType.Percentage)
                        .X2(100, LengthType.Percentage).Y2(0, LengthType.Percentage)
                        .AddStop(s => s
                            .Offset(0, StopUnitType.Percentage)
                            .Attribute("stop-color", "red"))
                        .AddStop(s => s
                            .Offset(100, StopUnitType.Percentage)
                            .Attribute("stop-color", "blue"))))

                // Rectangle that uses the pattern fill.
                .AddRect(r => r
                    .Rect(20, 20, 150, 150)
                    .Fill(p => p.PaintServerId("myPattern")))

                // Circle that uses the linear gradient fill.
                .AddCircle(c => c
                    .Cx(300).Cy(100).R(75)
                    .Fill(p => p.PaintServerId("myGradient")))

                // Build the SVG element into the document.
                .Build(document.RootElement);

            // Save the combined SVG.
            const string outputFile = "combined.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
