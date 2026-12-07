// Task: Create a pattern, reference it in a rectangle fill, and output the SVG file.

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
            // Build the SVG root element with a pattern definition and a rectangle that uses the pattern as fill
            var svg = new SVGSVGElementBuilder()
                .Width(400, LengthType.Px)
                .Height(200, LengthType.Px)

                // Define a reusable pattern with id "MyPattern"
                .AddPattern(p => p
                    .Id("MyPattern")
                    .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                    .Width(20).Height(20)

                    // Simple 2×2 colored squares inside the pattern
                    .AddRect(r => r.Rect(0, 0, 10, 10).Fill(Color.Red))
                    .AddRect(r => r.Rect(10, 0, 10, 10).Fill(Color.Blue))
                    .AddRect(r => r.Rect(0, 10, 10, 10).Fill(Color.Green))
                    .AddRect(r => r.Rect(10, 10, 10, 10).Fill(Color.Yellow))
                )

                // Add a rectangle that references the pattern for its fill
                .AddRect(r => r
                    .Rect(50, 50, 300, 100)
                    .Fill(pt => pt.PaintServerId("MyPattern"))
                )

                // Build the SVG element tree under the document's root element
                .Build(document.RootElement);

            // Save the resulting SVG file
            string outputPath = "pattern-rect.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
