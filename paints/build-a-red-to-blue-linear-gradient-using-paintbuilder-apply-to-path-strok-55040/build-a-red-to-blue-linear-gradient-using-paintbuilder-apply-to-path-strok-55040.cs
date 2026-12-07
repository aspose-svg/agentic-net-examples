// Task: Build a red‑to‑blue linear gradient using PaintBuilder, apply to path stroke, and write SVG.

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
            // Build the SVG root element, a linear gradient definition and a path that uses the gradient as its stroke
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(200).Height(200)                     // Canvas size
                .ViewBox(0, 0, 200, 200)                    // ViewBox for consistent coordinates
                .AddDefs(defs => defs
                    // Define a red‑to‑blue linear gradient
                    .AddLinearGradient(lg => lg
                        .Id("redToBlue")                     // Gradient identifier
                        .GradientUnits(CoordinateUnits.UserSpaceOnUse) // Use user space coordinates
                        .X1(0).Y1(0).X2(200).Y2(0)           // Horizontal gradient across the canvas
                        // Gradient stops
                        .AddStop(stop => stop
                            .Offset(0, StopUnitType.Percentage)
                            .StopColor(Color.Red))
                        .AddStop(stop => stop
                            .Offset(100, StopUnitType.Percentage)
                            .StopColor(Color.Blue))
                    )
                )
                // Add a simple horizontal line that uses the gradient for its stroke
                .AddPath(p => p
                    .D(d => d
                        .M(10, 100)   // Move to start point
                        .L(190, 100)  // Line to end point
                    )
                    .Stroke(pb => pb.PaintServerId("redToBlue")) // Reference the gradient via PaintBuilder
                    .StrokeWidth(5)                               // Make the stroke visible
                )
                .Build(document.RootElement); // Attach the built <svg> to the document

            // Save the resulting SVG file
            const string outputFile = "output.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
