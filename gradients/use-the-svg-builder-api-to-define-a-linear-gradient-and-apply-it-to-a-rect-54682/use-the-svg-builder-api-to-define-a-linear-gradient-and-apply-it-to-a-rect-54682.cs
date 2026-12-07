// Task: Use the SVG Builder API to define a linear gradient and apply it to a rectangle, then save.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Build the SVG structure with a linear gradient and a rectangle that uses it
            new SVGSVGElementBuilder()
                .Width(400).Height(200)                     // Canvas size
                .ViewBox(0, 0, 400, 200)                    // ViewBox
                .AddDefs(defs => defs
                    .AddLinearGradient(grad => grad
                        .Id("gradientFill")                 // Gradient identifier
                        .X1(0, LengthType.Percentage).Y1(0, LengthType.Percentage)
                        .X2(100, LengthType.Percentage).Y2(0, LengthType.Percentage)
                        // First color stop (red at 0%)
                        .AddStop(stop => stop
                            .Offset(0, StopUnitType.Percentage)
                            .StopColor(Color.Red))
                        // Second color stop (blue at 100%)
                        .AddStop(stop => stop
                            .Offset(100, StopUnitType.Percentage)
                            .StopColor(Color.Blue))))
                // Rectangle that fills with the defined gradient
                .AddRect(rect => rect
                    .Rect(20, 20, 360, 160)                // x, y, width, height
                    .Fill(paint => paint.PaintServerId("gradientFill")))
                // Build the SVG element into the document's root
                .Build(document.RootElement);

            // Save the resulting SVG file
            const string outputFile = "linear-gradient.svg";
            document.Save(outputFile);
            Console.WriteLine($"Saved {outputFile}");
        }
    }
}
