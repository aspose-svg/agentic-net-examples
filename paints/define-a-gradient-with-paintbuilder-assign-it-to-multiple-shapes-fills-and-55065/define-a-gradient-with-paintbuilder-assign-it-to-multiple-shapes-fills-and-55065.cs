// Task: Define a gradient with PaintBuilder, assign it to multiple shapes' fills, and save the combined SVG.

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
            // Build the root <svg> element, define a linear gradient in <defs>,
            // and add several shapes that use the gradient as their fill.
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400).Height(300)                     // Canvas size
                .ViewBox(0, 0, 400, 300)                    // ViewBox
                .AddDefs(defs => defs
                    .AddLinearGradient(grad => grad
                        .Id("myGradient")                    // Gradient identifier
                        .X1(0, LengthType.Percentage)        // Start point (0%)
                        .Y1(0, LengthType.Percentage)
                        .X2(100, LengthType.Percentage)      // End point (100%)
                        .Y2(0, LengthType.Percentage)
                        // Gradient stops
                        .AddStop(stop => stop
                            .Offset(0, StopUnitType.Percentage)
                            .StopColor(Color.Red))
                        .AddStop(stop => stop
                            .Offset(100, StopUnitType.Percentage)
                            .StopColor(Color.Blue))))
                // Rectangle using the gradient fill
                .AddRect(rect => rect
                    .Rect(50, 50, 100, 100)
                    .Fill(p => p.PaintServerId("myGradient")))
                // Circle using the same gradient fill
                .AddCircle(circle => circle
                    .Cx(250).Cy(100).R(50)
                    .Fill(p => p.PaintServerId("myGradient")))
                // Ellipse using the same gradient fill
                .AddEllipse(ellipse => ellipse
                    .Cx(150).Cy(200).Rx(80).Ry(40)
                    .Fill(p => p.PaintServerId("myGradient")))
                .Build(document.FirstChild as SVGSVGElement);

            // Save the combined SVG.
            document.Save("output.svg");
        }

        Console.WriteLine("Saved output.svg");
    }
}
