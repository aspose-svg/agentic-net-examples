// Task: Build an SVG applying a pattern defined with AddPattern to one shape and a gradient to another; save
//       the resulting artifact to a local file.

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
            // Build the root <svg> element with a pattern and a gradient defined in <defs>.
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400).Height(200)                         // Canvas size.
                .ViewBox(0, 0, 400, 200)                       // ViewBox.
                .AddDefs(defs => defs
                    // Linear gradient definition.
                    .AddLinearGradient(grad => grad
                        .Id("grad1")
                        .X1(0, LengthType.Percentage).Y1(0, LengthType.Percentage)
                        .X2(100, LengthType.Percentage).Y2(0, LengthType.Percentage)
                        .AddStop(stop => stop
                            .Offset(0, StopUnitType.Percentage)
                            .StopColor(Color.Gold))
                        .AddStop(stop => stop
                            .Offset(100, StopUnitType.Percentage)
                            .StopColor(Color.Teal)))
                    // Pattern definition.
                    .AddPattern(pat => pat
                        .Id("pat1")
                        .Rect(0, 0, 20, 20)                     // Tile size.
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                        .AddRect(r => r.Rect(0, 0, 10, 10).Fill(Color.LightGray))
                        .AddRect(r => r.Rect(10, 0, 10, 10).Fill(Color.DarkGray))
                        .AddRect(r => r.Rect(0, 10, 10, 10).Fill(Color.Gray))
                        .AddRect(r => r.Rect(10, 10, 10, 10).Fill(Color.Black))))
                // Shape that uses the pattern as fill.
                .AddRect(rect => rect
                    .Rect(20, 20, 150, 150)
                    .Fill(p => p.PaintServerId("pat1")))
                // Shape that uses the gradient as fill.
                .AddCircle(circle => circle
                    .Cx(300).Cy(100).R(50)
                    .Fill(p => p.PaintServerId("grad1")))
                // Build into the document's root element.
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG.
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
