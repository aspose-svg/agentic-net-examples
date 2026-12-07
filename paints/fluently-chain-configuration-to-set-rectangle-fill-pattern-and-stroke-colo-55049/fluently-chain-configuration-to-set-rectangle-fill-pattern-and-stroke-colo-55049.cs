// Task: Fluently chain configuration to set rectangle fill pattern and stroke color in one statement, then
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
        using (var document = new SVGDocument())
        {
            // Build the SVG: define a pattern and a rectangle that uses the pattern as fill
            // and sets a stroke color, all in a single fluent statement.
            var svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)
                .AddDefs(defs => defs
                    .AddPattern(p => p
                        .Id("myPattern")
                        .Width(20, LengthType.Percentage)
                        .Height(20, LengthType.Percentage)
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                        // Simple pattern content: a small gray rectangle
                        .AddRect(r => r
                            .Rect(0, 0, 10, 10)
                            .Fill(Color.LightGray))
                    )
                )
                .AddRect(r => r
                    .Rect(30, 30, 140, 140)                     // position and size
                    .Fill(pb => pb.PaintServerId("myPattern"))   // use the pattern as fill
                    .Stroke(Color.DarkBlue)                     // set stroke color
                )
                .Build(document.RootElement);

            // Save the resulting SVG
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
