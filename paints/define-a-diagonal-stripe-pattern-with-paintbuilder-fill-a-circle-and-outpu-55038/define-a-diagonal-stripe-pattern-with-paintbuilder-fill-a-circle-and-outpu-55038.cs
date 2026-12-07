// Task: Define a diagonal stripe pattern with PaintBuilder, fill a circle, and output the SVG.

// Program.cs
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
            // Build the <svg> root element with size and viewBox
            var svg = new SVGSVGElementBuilder()
                .Width(200, LengthType.Px)
                .Height(200, LengthType.Px)
                .ViewBox(0, 0, 200, 200)

                // Add a group that contains the pattern definition and the circle that uses it
                .AddG(g => g
                    // Define a diagonal‑stripe pattern
                    .AddPattern(p => p
                        .Id("diagStripes")                                 // pattern identifier
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                        .Width(10)                                         // tile width
                        .Height(10)                                        // tile height
                        // Background of the tile
                        .AddRect(r => r
                            .Rect(0, 0, 10, 10)
                            .Fill(Color.White))
                        // Diagonal line across the tile
                        .AddLine(l => l
                            .X1(0).Y1(0).X2(10).Y2(10)
                            .Stroke(Color.Black)
                            .StrokeWidth(2)))
                    // Add a circle that is filled with the pattern
                    .AddCircle(c => c
                        .Cx(100).Cy(100).R(80)
                        .Fill(pb => pb.PaintServerId("diagStripes"))))
                // Build the constructed hierarchy into the document's root <svg> element
                .Build(document.RootElement);

            // Save the resulting SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
