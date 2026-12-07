// Task: Set polygon fill to reference a predefined gradient ID via Builder API, then save SVG.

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
            // Build the SVG root element, a gradient definition and a polygon that uses it.
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400).Height(300)                     // Canvas size.
                .ViewBox(0, 0, 400, 300)                    // ViewBox.
                .AddDefs(defs => defs
                    // Define a linear gradient with id "myGrad".
                    .AddLinearGradient(lg => lg
                        .Id("myGrad")
                        .X1(0, LengthType.Percentage)
                        .Y1(0, LengthType.Percentage)
                        .X2(100, LengthType.Percentage)
                        .Y2(0, LengthType.Percentage)
                        // Gradient stops.
                        .AddStop(st => st.Offset(0, StopUnitType.Percentage).StopColor(Color.Red))
                        .AddStop(st => st.Offset(100, StopUnitType.Percentage).StopColor(Color.Blue))
                    )
                )
                // Add a polygon that references the gradient as its fill.
                .AddPolygon(poly => poly
                    .Points(new double[] { 100, 10, 200, 10, 150, 200 })
                    .Fill(p => p.PaintServerId("myGrad"))
                    .Stroke(Color.Black)
                    .StrokeWidth(2)
                )
                .Build(document.RootElement); // Attach to the document.

            // Save the SVG file.
            document.Save("output.svg");
            Console.WriteLine("Saved output.svg");
        }
    }
}
