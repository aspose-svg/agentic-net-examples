// Task: Create a visible SVG line, define a linear gradient in defs, reference it from the line's stroke
//       with PaintBuilder, and save SVG.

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
            // Build the root <svg> element, add a <defs> with a linear gradient,
            // then add a line that uses the gradient as its stroke.
            new SVGSVGElementBuilder()
                .Width(300).Height(100)                     // canvas size
                .AddDefs(d => d
                    .AddLinearGradient(g => g
                        .Id("grad1")                       // gradient identifier
                        .GradientUnits(CoordinateUnits.UserSpaceOnUse) // use user coordinates
                        .X1(0).Y1(0).X2(300).Y2(0)        // horizontal gradient across the line
                        // Gradient stops
                        .AddStop(s => s
                            .Offset(0, StopUnitType.Percentage)
                            .StopColor(Color.Red))
                        .AddStop(s => s
                            .Offset(100, StopUnitType.Percentage)
                            .StopColor(Color.Blue))))
                // Add a visible line that references the gradient for its stroke
                .AddLine(l => l
                    .X1(10).Y1(50).X2(290).Y2(50)          // line coordinates
                    .Stroke(p => p.PaintServerId("grad1")) // use the gradient as stroke
                    .StrokeWidth(8))                       // make the line thick enough to see the gradient
                .Build(document.RootElement);               // attach everything to the document

            // Save the SVG file
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
