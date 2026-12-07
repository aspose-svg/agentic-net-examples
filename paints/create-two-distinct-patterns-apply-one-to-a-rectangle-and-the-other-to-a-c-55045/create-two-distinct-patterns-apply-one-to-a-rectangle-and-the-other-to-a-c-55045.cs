// Task: Create two distinct patterns, apply one to a rectangle and the other to a circle, then output SVG.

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
            // Build the SVG content using the fluent builder API
            new SVGSVGElementBuilder()
                // Set the size of the root <svg> element
                .Width(100, LengthType.Percentage)
                .Height(100, LengthType.Percentage)
                .ViewBox(0, 0, 200, 200)

                // Define the first pattern (used for the rectangle)
                .AddPattern(p => p
                    .Id("PatternRect")
                    .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                    .Width(20).Height(20)
                    .AddRect(r => r
                        .Rect(0, 0, 10, 10)
                        .Fill(Color.Red))
                    .AddRect(r => r
                        .Rect(10, 0, 10, 10)
                        .Fill(Color.Blue))
                    .AddRect(r => r
                        .Rect(0, 10, 10, 10)
                        .Fill(Color.Green))
                    .AddRect(r => r
                        .Rect(10, 10, 10, 10)
                        .Fill(Color.Yellow)))

                // Define the second pattern (used for the circle)
                .AddPattern(p => p
                    .Id("PatternCircle")
                    .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                    .Width(30).Height(30)
                    .AddCircle(c => c
                        .Cx(15).Cy(15).R(7)
                        .Fill(Color.Purple)))

                // Add a rectangle that uses the first pattern as its fill
                .AddRect(r => r
                    .X(20).Y(20)
                    .Width(80).Height(80)
                    .Fill(pt => pt.PaintServerId("PatternRect")))

                // Add a circle that uses the second pattern as its fill
                .AddCircle(c => c
                    .Cx(150).Cy(150).R(40)
                    .Fill(pt => pt.PaintServerId("PatternCircle")))

                // Build the constructed SVG tree into the document's root element
                .Build(document.RootElement);

            // Save the resulting SVG file
            string outputPath = "patterns.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
