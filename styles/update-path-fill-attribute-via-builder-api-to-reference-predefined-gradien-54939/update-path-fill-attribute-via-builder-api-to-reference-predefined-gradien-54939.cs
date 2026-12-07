// Task: Update path fill attribute via Builder API to reference predefined gradient, then save SVG.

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
            // Build the root <svg> element, add a linear gradient definition,
            // then add a path that uses the gradient as its fill.
            SVGSVGElement svg = new SVGSVGElementBuilder()
                .Width(400).Height(300)
                .AddDefs(defs => defs
                    // Define a linear gradient with id "myGrad".
                    .AddLinearGradient(lg =>
                    {
                        lg.Id("myGrad");
                        // Set gradient vector attributes via fluent setters.
                        lg.X1(0, LengthType.Percentage);
                        lg.Y1(0, LengthType.Percentage);
                        lg.X2(100, LengthType.Percentage);
                        lg.Y2(0, LengthType.Percentage);
                        // First stop – red at 0%.
                        lg.AddStop(s => s
                            .Offset(0, StopUnitType.Percentage)
                            .StopColor(Color.Red));
                        // Second stop – blue at 100%.
                        lg.AddStop(s => s
                            .Offset(100, StopUnitType.Percentage)
                            .StopColor(Color.Blue));
                    }))
                // Add a simple closed path that will be filled with the gradient.
                .AddPath(p => p
                    .D(d => d
                        .M(50, 150)   // Move to start point.
                        .L(350, 150)  // Line to second point.
                        .L(200, 50)   // Line to third point.
                        .Z())          // Close the path.
                    // Reference the gradient as the fill paint server.
                    .Fill(f => f.PaintServerId("myGrad"))
                    .Stroke(Color.Black)
                    .StrokeWidth(2))
                // Build the <svg> element into the document's root.
                .Build(document.FirstChild as SVGSVGElement);

            // Save the resulting SVG file.
            string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
