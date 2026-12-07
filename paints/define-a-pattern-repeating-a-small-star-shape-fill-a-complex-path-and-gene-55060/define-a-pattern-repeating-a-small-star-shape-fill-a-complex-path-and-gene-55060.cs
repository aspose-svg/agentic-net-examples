// Task: Define a pattern repeating a small star shape, fill a complex path, and generate the SVG document.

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
            // Build the <svg> root element, define a pattern and a complex path that uses the pattern as fill
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400).Height(400)
                .ViewBox(0, 0, 400, 400)

                // Define the reusable star pattern
                .AddDefs(defs => defs
                    .AddPattern(p => p
                        .Id("starPattern")                     // pattern identifier
                        .Rect(0, 0, 20, 20)                    // tile size
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse)
                        // Star shape inside the pattern tile
                        .AddPath(star => star
                            .D(d => d
                                .M(10, 0)   // move to top point
                                .L(12, 7)
                                .L(20, 7)
                                .L(13, 12)
                                .L(15, 20)
                                .L(10, 15)
                                .L(5, 20)
                                .L(7, 12)
                                .L(0, 7)
                                .L(8, 7)
                                .Z())        // close the star path
                            .Fill(Color.Gold))))   // star colour

                // Create a complex path (a simple triangle here) and fill it with the pattern
                .AddPath(p => p
                    .D(d => d
                        .M(100, 300)
                        .L(300, 300)
                        .L(200, 100)
                        .Z())
                    .Fill(paint => paint.PaintServerId("starPattern")))

                // Build the SVG element into the document
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG file
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
