// Task: Configure a circle's fill with a gradient and its stroke with a pattern using PaintBuilder, then
//       save.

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
            // Build the <svg> root element
            new SVGSVGElementBuilder()
                .Width(200, LengthType.Percentage)
                .Height(200, LengthType.Percentage)
                .ViewBox(0, 0, 200, 200)

                // Define reusable paint servers: a linear gradient and a pattern
                .AddDefs(defs => defs
                    // Linear gradient for the circle fill
                    .AddLinearGradient(lg => lg
                        .Id("grad1")
                        .X1(0, LengthType.Percentage)
                        .Y1(0, LengthType.Percentage)
                        .X2(100, LengthType.Percentage)
                        .Y2(0, LengthType.Percentage)
                        .GradientUnits(CoordinateUnits.UserSpaceOnUse)
                        .AddStop(s => s.Offset(0, StopUnitType.Percentage).StopColor(Color.Red))
                        .AddStop(s => s.Offset(100, StopUnitType.Percentage).StopColor(Color.Blue))
                    )
                    // Pattern for the circle stroke
                    .AddPattern(p => p
                        .Id("pat1")
                        .Width(20)
                        .Height(20)
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                        .AddCircle(c => c.Cx(10).Cy(10).R(5).Fill(Color.Yellow))
                    )
                )

                // Add the circle that uses the gradient fill and pattern stroke
                .AddCircle(c => c
                    .Cx(100).Cy(100).R(80)
                    .Fill(pb => pb.PaintServerId("grad1"))
                    .Stroke(pb => pb.PaintServerId("pat1"))
                    .StrokeWidth(4)
                )
                // Build the SVG tree into the document's root element
                .Build(document.RootElement);

            // Save the resulting SVG file
            document.Save("circle-gradient-pattern.svg");
        }

        Console.WriteLine("Saved circle-gradient-pattern.svg");
    }
}
