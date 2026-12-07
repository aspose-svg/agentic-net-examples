// Task: Create a complex SVG graphic by chaining builders for shapes, lines, and text, then save it.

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
            // Build the <svg> root element and add shapes, a line, a path and text using fluent builders
            new SVGSVGElementBuilder()
                .Width(600).Height(400)                     // Canvas size
                .ViewBox(0, 0, 600, 400)                   // Coordinate system
                // Group containing a circle, a line and a custom path
                .AddG(g => g
                    .AddCircle(c => c
                        .Cx(150).Cy(200).R(80)            // Circle at (150,200) radius 80
                        .Fill(Color.LightBlue)
                        .Stroke(Color.DarkBlue)
                        .StrokeWidth(3))
                    .AddLine(l => l
                        .X1(300).Y1(50).X2(500).Y2(350)   // Simple line
                        .Stroke(Color.Red)
                        .StrokeWidth(4))
                    .AddPath(p => p
                        .D(d => d
                            .M(100, 300)                  // Move to start
                            .C(150, 250, 250, 350, 300, 300) // Cubic Bézier curve
                            .Z())                         // Close path
                        .Fill(Color.Green)
                        .Stroke(Color.Black)
                        .StrokeWidth(2)))
                // Add a text element
                .AddText(t => t
                    .X(50).Y(50)                           // Position
                    .Fill(Color.Black)
                    .FontSize(24)                          // Font size (points)
                    .AddContent("Complex SVG via Builders"))
                // Build the element hierarchy into the document's root <svg>
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
