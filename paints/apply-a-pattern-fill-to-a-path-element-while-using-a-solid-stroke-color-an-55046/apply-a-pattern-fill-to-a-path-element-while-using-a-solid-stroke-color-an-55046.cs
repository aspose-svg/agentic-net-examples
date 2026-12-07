// Task: Apply a pattern fill to a path element while using a solid stroke color, and generate SVG.

// Program.cs
using System;
using System.Drawing;                     // System.Drawing.Color
using Aspose.Svg;                         // SVGDocument, SVGSVGElement
using Aspose.Svg.Builder;                 // SVGSVGElementBuilder, SVGPatternElementBuilder, SVGPathElementBuilder, CoordinateUnits

class Program
{
    static void Main()
    {
        // Create a new SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the <svg> root, a pattern definition and a path that uses the pattern
            var svg = new SVGSVGElementBuilder()
                .Width(500)                     // canvas width
                .Height(500)                    // canvas height
                .ViewBox(0, 0, 400, 400)        // viewBox for scaling
                .AddG(g => g
                    // Define a pattern with id "dots"
                    .AddPattern(p => p
                        .Id("dots")
                        .PatternUnits(CoordinateUnits.UserSpaceOnUse) // pattern coordinates are absolute
                        .Width(20)      // tile width
                        .Height(20)     // tile height
                        // Motif: two circles of different colours
                        .AddCircle(c => c
                            .Cx(5).Cy(5).R(3)
                            .Fill(Color.Navy))
                        .AddCircle(c => c
                            .Cx(15).Cy(15).R(3)
                            .Fill(Color.Gold))
                    )
                    // Add a path that spans several pattern tiles
                    .AddPath(p => p
                        .D(d => d
                            .M(10, 10)      // move to start
                            .L(300, 10)     // line to top‑right
                            .L(300, 300)    // line to bottom‑right
                            .L(10, 300)     // line to bottom‑left
                            .Z())            // close path
                        // Fill with the pattern defined above
                        .Fill(pt => pt.PaintServerId("dots"))
                        // Solid stroke colour
                        .Stroke(Color.Black))
                )
                .Build(document.FirstChild as SVGSVGElement);

            // Save the generated SVG
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
