// Task: Build an SVG with a shape having both pattern fill and gradient stroke, then generate file.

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
            // Build the SVG root element with a viewbox and definitions.
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400).Height(200)
                .ViewBox(0, 0, 400, 200)
                // Define a pattern (fill) and a linear gradient (stroke) in <defs>.
                .AddDefs(defs => defs
                    // Pattern definition – two circles of different colours.
                    .AddPattern(p => p
                        .Id("dotPattern")
                        .ViewBox(0, 0, 20, 20)
                        .Width(20, LengthType.Percentage)
                        .Height(20, LengthType.Percentage)
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                        .AddCircle(c => c.Cx(5).Cy(5).R(3).Fill(Color.Navy))
                        .AddCircle(c => c.Cx(15).Cy(15).R(3).Fill(Color.Gold)))
                    // Linear gradient definition – red to blue.
                    .AddLinearGradient(g => g
                        .Id("strokeGrad")
                        .X1(0, LengthType.Percentage).Y1(0, LengthType.Percentage)
                        .X2(100, LengthType.Percentage).Y2(0, LengthType.Percentage)
                        .AddStop(s => s
                            .Offset(0, StopUnitType.Percentage)
                            .Attribute("stop-color", "red"))
                        .AddStop(s => s
                            .Offset(100, StopUnitType.Percentage)
                            .Attribute("stop-color", "blue"))))
                // Rectangle that uses the pattern for fill and the gradient for stroke.
                .AddRect(r => r
                    .Rect(50, 50, 300, 100)
                    .Fill(p => p.PaintServerId("dotPattern"))
                    .Stroke(p => p.PaintServerId("strokeGrad")))
                // Build the SVG element tree.
                .Build(document.FirstChild as SVGSVGElement);

            // Save the generated SVG.
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
