// Task: Use the SVG Builder API to generate a path with complex commands and save as builder_path.svg.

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
            // Build the root <svg> element with size and viewBox,
            // then add a single <path> element that contains a complex series of commands.
            var svg = new SVGSVGElementBuilder()
                .Width(400).Height(300)
                .ViewBox(0, 0, 400, 300)
                .AddPath(p => p
                    .D(d => d
                        .M(50, 250)                                   // Move to
                        .C(150, 50, 250, 50, 350, 250)                // Cubic Bézier curve
                        .L(350, 250)                                   // Line to (redundant, keeps point)
                        .A(50, 50, 0, false, true, 300, 200)          // Arc (largeArcFlag, sweepFlag)
                        .Q(200, 100, 100, 200)                         // Quadratic Bézier curve
                        .Z())                                          // Close path
                    .Stroke(Color.Blue)                                 // Outline colour
                    .StrokeWidth(2))                                    // Outline thickness
                .Build(document.FirstChild as SVGSVGElement);

            // Save the generated SVG to a file in the current working directory.
            const string outputFile = "builder_path.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
