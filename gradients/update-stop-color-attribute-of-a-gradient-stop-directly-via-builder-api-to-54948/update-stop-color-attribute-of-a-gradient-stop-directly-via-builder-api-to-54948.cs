// Task: Update stop-color attribute of a gradient stop directly via Builder API to change gradient hue, then
//       save.

using System;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document.
        using (var document = new SVGDocument())
        {
            // Build the root <svg> element with a linear gradient definition.
            new SVGSVGElementBuilder()
                .Width(400).Height(300)
                .AddDefs(defs => defs
                    .AddLinearGradient(grad => grad
                        .Id("myGradient")
                        // First stop: update its color to green via the Builder API.
                        .AddStop(stop => stop
                            .Offset(0)               // 0%
                            .StopColor(Color.Green)) // Updated hue
                        // Second stop: blue.
                        .AddStop(stop => stop
                            .Offset(1)               // 100%
                            .StopColor(Color.Blue)))
                )
                // Build the SVG element into the document's root.
                .Build(document.RootElement);

            // Save the SVG file.
            const string outputPath = "output.svg";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
