// Task: Create reusable "dots" pattern, reference it via PaintServerId in a polygon fill, then save.

// Program.cs
using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Output file name
        string outputPath = "dotsPattern.svg";

        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the root <svg> element and its content
            var svg = new SVGSVGElementBuilder()
                // Set canvas size
                .Width(200).Height(200) // use overload without LengthType
                .ViewBox(0, 0, 200, 200)

                // Define a reusable "dots" pattern inside a <defs> section
                .AddPattern(p => p
                    .Id("dotsPattern")                     // pattern identifier
                    .PatternUnits(CoordinateUnits.UserSpaceOnUse) // use absolute coordinates
                    .Width(10).Height(10)                  // tile size
                    // Add a small black circle as the dot
                    .AddCircle(c => c
                        .Cx(5).Cy(5).R(2)                 // position and radius
                        .Fill(Color.Black)))               // dot colour

                // Add a polygon that uses the pattern as its fill
                .AddPolygon(poly =>
                {
                    // Define the polygon points (a simple triangle)
                    poly.Attribute("points", "50,10 150,10 100,150");
                    // Apply the pattern via PaintServerId
                    poly.Fill(pb => pb.PaintServerId("dotsPattern"));
                })

                // Build the SVG tree under the document's root element
                .Build(document.RootElement);

            // Save the resulting SVG file
            document.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
