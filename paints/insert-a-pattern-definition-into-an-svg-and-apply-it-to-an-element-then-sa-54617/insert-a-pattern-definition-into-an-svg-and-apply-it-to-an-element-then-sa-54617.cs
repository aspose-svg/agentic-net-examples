// Task: Insert a pattern definition into an SVG and apply it to an element, then save the SVG.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element, define a pattern and a rectangle that uses it.
            var svg = new SVGSVGElementBuilder()
                .Width(200, LengthType.Percentage)
                .Height(200, LengthType.Percentage)
                .ViewBox(0, 0, 200, 200)
                .AddG(g => g
                    // Define a pattern with id "myPattern".
                    .AddPattern(p => p
                        .Id("myPattern")
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                        .Rect(0, 0, 20, 20) // pattern tile size
                        // Small squares inside the pattern.
                        .AddRect(r => r.Rect(0, 0, 10, 10).Fill(Color.LightGray))
                        .AddRect(r => r.Rect(10, 0, 10, 10).Fill(Color.DarkGray))
                        .AddRect(r => r.Rect(0, 10, 10, 10).Fill(Color.LightGray))
                        .AddRect(r => r.Rect(10, 10, 10, 10).Fill(Color.DarkGray))
                    )
                    // Add a rectangle that uses the pattern as its fill.
                    .AddRect(r => r
                        .X(20).Y(20)
                        .Width(160).Height(160)
                        .Fill(pt => pt.PaintServerId("myPattern"))
                    )
                )
                // Build the SVG tree under the document's root element.
                .Build(document.RootElement);

            // Save the resulting SVG file.
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
