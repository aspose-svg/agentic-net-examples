// Task: Use the SVG Builder API to build a group containing multiple shapes and save as builder_group.svg.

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
            // Build the <svg> root element with size and a group of shapes
            new SVGSVGElementBuilder()
                .Width(400)
                .Height(300)
                .AddG(g => g
                    .Id("shapesGroup")
                    // Rectangle
                    .AddRect(r => r
                        .Rect(20, 20, 120, 80)
                        .Fill(Color.Red))
                    // Circle
                    .AddCircle(c => c
                        .Cx(200).Cy(100).R(40)
                        .Fill(Color.Blue))
                    // Ellipse
                    .AddEllipse(e => e
                        .Cx(300).Cy(150).Rx(50).Ry(30)
                        .Fill(Color.Green))
                    // Line
                    .AddLine(l => l
                        .X1(0).Y1(0).X2(400).Y2(300)
                        .Stroke(Color.Black)
                        .StrokeWidth(2))
                    // Polygon
                    .AddPolygon(p => p
                        .Points(new double[] { 200, 10, 250, 190, 160, 210 })
                        .Fill(Color.Orange)))
                .Build(document.RootElement); // Insert the group into the document

            // Save the resulting SVG file
            document.Save("builder_group.svg");
        }

        Console.WriteLine("Saved builder_group.svg");
    }
}
