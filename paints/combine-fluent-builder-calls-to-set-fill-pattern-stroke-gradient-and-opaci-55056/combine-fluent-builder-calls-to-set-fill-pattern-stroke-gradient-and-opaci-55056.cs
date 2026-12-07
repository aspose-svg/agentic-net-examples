// Task: Combine fluent builder calls to set fill pattern, stroke gradient, and opacity on a shape, then
//       generate SVG.

// Program.cs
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
            // Build the SVG root element, define a pattern and a linear gradient in <defs>,
            // then add a rectangle that uses the pattern as fill, the gradient as stroke,
            // and set its opacity.
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400).Height(300)                     // canvas size
                .ViewBox(0, 0, 400, 300)                    // viewBox
                .AddDefs(defs => defs
                    // ---- Fill pattern definition ----
                    .AddPattern(p => p
                        .Id("myPattern")
                        .ViewBox(0, 0, 10, 10)
                        .Width(10, LengthType.Percentage)
                        .Height(10, LengthType.Percentage)
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                        // two squares to form a simple checker pattern
                        .AddRect(r => r.Rect(0, 0, 5, 5).Fill(Color.LightGray))
                        .AddRect(r => r.Rect(5, 5, 5, 5).Fill(Color.DarkGray))
                    )
                    // ---- Stroke gradient definition ----
                    .AddLinearGradient(g => g
                        .Id("myGradient")
                        .X1(0, LengthType.Percentage).Y1(0, LengthType.Percentage)
                        .X2(100, LengthType.Percentage).Y2(0, LengthType.Percentage)
                        .AddStop(s => s.Offset(0, StopUnitType.Percentage).StopColor(Color.Blue))
                        .AddStop(s => s.Offset(100, StopUnitType.Percentage).StopColor(Color.Red))
                    )
                )
                // ---- Shape that uses the pattern, gradient and opacity ----
                .AddRect(r => r
                    .Rect(50, 50, 300, 200)                     // x, y, width, height
                    .Fill(p => p.PaintServerId("myPattern"))    // fill from pattern
                    .Stroke(p => p.PaintServerId("myGradient")) // stroke from gradient
                    .StrokeWidth(4)                             // visible stroke
                    .Opacity(0.7)                               // 70 % opacity
                )
                .Build(document.RootElement); // attach everything to the document root

            // Save the generated SVG.
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
