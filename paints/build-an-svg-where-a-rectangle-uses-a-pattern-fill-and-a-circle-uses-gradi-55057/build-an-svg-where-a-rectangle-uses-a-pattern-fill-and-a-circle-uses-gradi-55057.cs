// Task: Build an SVG where a rectangle uses a pattern fill and a circle uses gradient fill, then save.

// Program.cs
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
            // Build the SVG root element, definitions (pattern + gradient) and shapes
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400)                     // Set width in user units
                .Height(300)                    // Set height in user units
                .ViewBox(0, 0, 400, 300)
                .AddDefs(defs => defs
                    // Pattern definition
                    .AddPattern(p => p
                        .Id("myPattern")
                        .Rect(0, 0, 20, 20)                     // pattern tile size
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                        .AddRect(r => r.Rect(0, 0, 10, 10).Fill(Color.LightBlue))
                        .AddRect(r => r.Rect(10, 0, 10, 10).Fill(Color.LightCoral))
                        .AddRect(r => r.Rect(0, 10, 10, 10).Fill(Color.LightGreen))
                        .AddRect(r => r.Rect(10, 10, 10, 10).Fill(Color.LightYellow))
                    )
                    // Linear gradient definition
                    .AddLinearGradient(g => g
                        .Id("myGradient")
                        .X1(0, LengthType.Percentage).Y1(0, LengthType.Percentage)
                        .X2(100, LengthType.Percentage).Y2(0, LengthType.Percentage)
                        .AddStop(s => s.Offset(0, StopUnitType.Percentage).StopColor(Color.Blue))
                        .AddStop(s => s.Offset(100, StopUnitType.Percentage).StopColor(Color.Green))
                    )
                )
                // Rectangle that uses the pattern fill
                .AddRect(r => r
                    .X(50).Y(50)
                    .Width(150).Height(100)
                    .Fill(pt => pt.PaintServerId("myPattern"))
                )
                // Circle that uses the gradient fill
                .AddCircle(c => c
                    .Cx(300).Cy(150).R(50)
                    .Fill(pt => pt.PaintServerId("myGradient"))
                )
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG file
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
